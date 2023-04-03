namespace MFoundation


#nowarn "3513"

open System
open System.Diagnostics.CodeAnalysis
open System.Runtime.CompilerServices
open Microsoft.FSharp.Core.CompilerServices
open Microsoft.FSharp.Core.CompilerServices.StateMachineHelpers
open IOBuilderTypes

[<ExcludeFromCodeCoverage>]
type IOBuilder internal () =
    inherit IOBuilderBase()
    static member RunDynamic(code: IOCode<'T, 'T, 'Error>) : IO<'T, 'Error> =
        let resumptionInfo =
            { new IOResumptionDynamicInfo<'T, 'Error>(fun sm -> code.Invoke(&sm)) with
                member info.MoveNext(sm) =
                    let mutable savedExn = null
                    try
                        sm.ResumptionDynamicInfo.ResumptionData <- null
                        if info.ResumptionFunc.Invoke(&sm) then
                            sm.Data.MethodBuilder.SetResult(sm.Data.Result)
                        else
                            let mutable awaiter = sm.ResumptionDynamicInfo.ResumptionData :?> ICriticalNotifyCompletion
                            assert not (isNull awaiter)
                            sm.Data.MethodBuilder.AwaitUnsafeOnCompleted(&awaiter, &sm)
                    with exn ->
                        savedExn <- exn
                    match savedExn with
                    | null -> ()
                    | exn ->
                        // 通常フローで想定しない例外は、タスク的な例外として返す
                        sm.Data.MethodBuilder.SetException(exn)

                member _.SetStateMachine(sm, state) = sm.Data.MethodBuilder.SetStateMachine(state)
            }
        let mutable sm = IOStateMachine<'T, 'Error>()
        sm.ResumptionDynamicInfo <- resumptionInfo
        sm.Data.MethodBuilder <- AsyncValueTaskMethodBuilder<Result<'T, 'Error>>.Create()
        sm.Data.MethodBuilder.Start(&sm)
        sm.Data.MethodBuilder.Task

    member inline _.Run(code: IOCode<'T, 'T, 'Error>) : IO<'T, 'Error> =
        if __useResumableCode then
            __stateMachine<IOStateMachineData<'T, 'Error>, IO<'T, 'Error>>
                (MoveNextMethodImpl<_>(fun sm ->
                    __resumeAt sm.ResumptionPoint
                    let mutable __stack_exn: Exception = null
                    try
                        let __stack_code_fin = code.Invoke(&sm)
                        if __stack_code_fin then
                            sm.Data.MethodBuilder.SetResult(sm.Data.Result)
                    with exn ->
                        __stack_exn <- exn
                    match __stack_exn with
                    | null -> ()
                    | exn ->
                        // 通常フローで想定しない例外は、タスク的な例外として返す
                        sm.Data.MethodBuilder.SetException(exn)
                ))
                (SetStateMachineMethodImpl<_>(fun sm state -> sm.Data.MethodBuilder.SetStateMachine(state)))
                (AfterCode<_, _>(fun sm ->
                    sm.Data.MethodBuilder <- AsyncValueTaskMethodBuilder<Result<'T, 'Error>>.Create()
                    sm.Data.MethodBuilder.Start(&sm)
                    sm.Data.MethodBuilder.Task
                ))
        else
            IOBuilder.RunDynamic(code)

    member inline _.TryWith(body: IOCode<'T, 'Ok, 'Error>, catch: 'Error -> IOCode<'T, 'Ok, 'Error>) =
        IOCode<'T, 'Ok, 'Error>(fun sm ->
            let __stack_fin = body.Invoke(&sm)
            if __stack_fin then
                // Result<'Ok, 'Error> のデフォルト値が Ok なので、明示的に Error が代入された = 早期リターンしそうになった場合のみヒットする
                match sm.Data.Result with
                | Ok(_) -> true
                | Error(error) -> (catch error).Invoke(&sm)
            else
                false
        )


[<AutoOpen; ExcludeFromCodeCoverage>]
module IOBuilderExtensions2 =
    // Wrap による Error の自動変換
    type IOBuilder with
        [<NoEagerConstraintApplication>]
        static member inline BindDynamic
            (
                sm: byref<IOStateMachine<'Ok, 'Error>>,
                task: IO<'T, 'InnerError>,
                continuation: 'T -> IOCode<'U, 'Ok, 'Error>
            ) =
            let mutable awaiter = task.GetAwaiter()
            let cont =
                IOResumptionFunc<'Ok, 'Error>(fun sm ->
                    match awaiter.GetResult() with
                    | Error(error) ->
                        sm.Data.Result <- Error(Error.wrap error)
                        true
                    | Ok(result) -> (continuation result).Invoke(&sm)
                )
            if awaiter.IsCompleted then
                cont.Invoke(&sm)
            else
                sm.ResumptionDynamicInfo.ResumptionData <- awaiter :> ICriticalNotifyCompletion
                sm.ResumptionDynamicInfo.ResumptionFunc <- cont
                false


        [<NoEagerConstraintApplication>]
        member inline _.Bind(task: IO<'T, 'InnerError>, continuation: 'T -> IOCode<'U, 'Ok, 'Error>) =
            IOCode<'U, 'Ok, 'Error>(fun sm ->
                if __useResumableCode then
                    let mutable awaiter = task.GetAwaiter()
                    let mutable __stack_fin = true
                    if not awaiter.IsCompleted then
                        let __stack_yield_fin = ResumableCode.Yield().Invoke(&sm)
                        __stack_fin <- __stack_yield_fin
                    if __stack_fin then
                        let __stack_result = awaiter.GetResult()
                        match __stack_result with
                        | Error(__stack_error) ->
                            sm.Data.Result <- Error(Error.wrap __stack_error)
                            true
                        | Ok(result) -> (continuation result).Invoke(&sm)
                    else
                        sm.Data.MethodBuilder.AwaitUnsafeOnCompleted(&awaiter, &sm)
                        false
                else
                    IOBuilder.BindDynamic(&sm, task, continuation)
            )

        member inline this.ReturnFrom(task: IO<'T, 'Error>) = this.Bind(task, (fun v -> this.Return(v)))


[<AutoOpen; ExcludeFromCodeCoverage>]
module IOBuilderExtensions1 =
    // 全体と一致するErrorを持つBind
    type IOBuilder with
        static member inline BindDynamic
            (
                sm: byref<IOStateMachine<'Ok, 'Error>>,
                task: IO<'T, 'Error>,
                continuation: 'T -> IOCode<'U, 'Ok, 'Error>
            ) =
            let mutable awaiter = task.GetAwaiter()
            let cont =
                IOResumptionFunc<'Ok, 'Error>(fun sm ->
                    match awaiter.GetResult() with
                    | Error(error) ->
                        sm.Data.Result <- Error(error)
                        true
                    | Ok(result) -> (continuation result).Invoke(&sm)
                )
            if awaiter.IsCompleted then
                cont.Invoke(&sm)
            else
                sm.ResumptionDynamicInfo.ResumptionData <- awaiter :> ICriticalNotifyCompletion
                sm.ResumptionDynamicInfo.ResumptionFunc <- cont
                false

        member inline _.Bind(task: IO<'T, 'Error>, continuation: 'T -> IOCode<'U, 'Ok, 'Error>) =
            IOCode<'U, 'Ok, 'Error>(fun sm ->
                if __useResumableCode then
                    let mutable awaiter = task.GetAwaiter()
                    let mutable __stack_fin = true
                    if not awaiter.IsCompleted then
                        let __stack_yield_fin = ResumableCode.Yield().Invoke(&sm)
                        __stack_fin <- __stack_yield_fin
                    if __stack_fin then
                        let __stack_result = awaiter.GetResult()
                        match __stack_result with
                        | Error(__stack_error) ->
                            sm.Data.Result <- Error(__stack_error)
                            true
                        | Ok(result) -> (continuation result).Invoke(&sm)
                    else
                        sm.Data.MethodBuilder.AwaitUnsafeOnCompleted(&awaiter, &sm)
                        false
                else
                    IOBuilder.BindDynamic(&sm, task, continuation)
            )

        member inline this.ReturnFrom(task: IO<'T, 'Error>) = this.Bind(task, (fun v -> this.Return(v)))
