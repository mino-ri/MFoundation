namespace MFoundation


#nowarn "3513"

open System
open System.Threading.Tasks
open System.Diagnostics.CodeAnalysis
open System.Runtime.CompilerServices
open Microsoft.FSharp.Core.CompilerServices
open Microsoft.FSharp.Core.CompilerServices.StateMachineHelpers
open IOBuilderTypes

[<ExcludeFromCodeCoverage>]
type IOCatchBuilder internal () =
    inherit IOBuilderBase()
    static member inline RunDynamic(code: IOCode<'T, 'T, 'Error>) : IO<'T, 'Error> =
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
                    | exn -> sm.Data.MethodBuilder.SetResult(Error(Error.wrap exn))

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
                    | exn -> sm.Data.MethodBuilder.SetResult(Error(Error.wrap exn))
                ))
                (SetStateMachineMethodImpl<_>(fun sm state -> sm.Data.MethodBuilder.SetStateMachine(state)))
                (AfterCode<_, _>(fun sm ->
                    sm.Data.MethodBuilder <- AsyncValueTaskMethodBuilder<Result<'T, 'Error>>.Create()
                    sm.Data.MethodBuilder.Start(&sm)
                    sm.Data.MethodBuilder.Task
                ))
        else
            IOCatchBuilder.RunDynamic(code)

    member inline _.TryWith(body: IOCode<'T, 'Ok, 'Error>, catch: exn -> IOCode<'T, 'Ok, 'Error>) : IOCode<'T, 'Ok, 'Error> =
        ResumableCode.TryWith(body, catch)


[<AutoOpen; ExcludeFromCodeCoverage>]
module IOCatchBuilderExtensions2 =
    // TaskLike型
    type IOCatchBuilder with
        [<NoEagerConstraintApplication>]
        static member inline BindDynamic
            (
                sm: byref<IOStateMachine<'Ok, 'Error>>,
                task: 'TaskLike when Tasklike<'TaskLike, 'Awaiter, 'T>,
                continuation: 'T -> IOCode<'U, 'Ok, 'Error>
            ) =
            let mutable awaiter = task.GetAwaiter()
            let cont =
                IOResumptionFunc<'Ok, 'Error>(fun sm ->
                    let result = awaiter.GetResult()
                    (continuation result).Invoke(&sm)
                )
            if awaiter.IsCompleted then
                cont.Invoke(&sm)
            else
                sm.ResumptionDynamicInfo.ResumptionData <- awaiter :> ICriticalNotifyCompletion
                sm.ResumptionDynamicInfo.ResumptionFunc <- cont
                false

        [<NoEagerConstraintApplication>]
        member inline _.Bind(task: 'TaskLike when Tasklike<'TaskLike, 'Awaiter, 'T>, continuation: 'T -> IOCode<'U, 'Ok, 'Error>) =
            IOCode<'U, 'Ok, 'Error>(fun sm ->
                if __useResumableCode then
                    let mutable awaiter = task.GetAwaiter()
                    let mutable __stack_fin = true
                    if not awaiter.IsCompleted then
                        let __stack_yield_fin = ResumableCode.Yield().Invoke(&sm)
                        __stack_fin <- __stack_yield_fin
                    if __stack_fin then
                        let result = awaiter.GetResult()
                        (continuation result).Invoke(&sm)
                    else
                        sm.Data.MethodBuilder.AwaitUnsafeOnCompleted(&awaiter, &sm)
                        false
                else
                    IOCatchBuilder.BindDynamic(&sm, task, continuation)
            )

        [<NoEagerConstraintApplication>]
        member inline this.ReturnFrom(task: 'TaskLike when Tasklike<'TaskLike, 'Awaiter, 'T>) : IOCode<'T, 'T, 'Error> =
            this.Bind(task, (fun v -> this.Return(v)))


[<AutoOpen; ExcludeFromCodeCoverage>]
module IOCatchBuilderExtensions1 =
    // Task型
    type IOCatchBuilder with
        [<NoEagerConstraintApplication>]
        static member inline BindDynamic
            (
                sm: byref<IOStateMachine<'Ok, 'Error>>,
                task: Task<'T>,
                continuation: 'T -> IOCode<'U, 'Ok, 'Error>
            ) =
            let mutable awaiter = task.GetAwaiter()
            let cont =
                IOResumptionFunc<'Ok, 'Error>(fun sm ->
                    let result = awaiter.GetResult()
                    (continuation result).Invoke(&sm)
                )
            if awaiter.IsCompleted then
                cont.Invoke(&sm)
            else
                sm.ResumptionDynamicInfo.ResumptionData <- awaiter :> ICriticalNotifyCompletion
                sm.ResumptionDynamicInfo.ResumptionFunc <- cont
                false

        [<NoEagerConstraintApplication>]
        member inline _.Bind(task: Task<'T>, continuation: 'T -> IOCode<'U, 'Ok, 'Error>) =
            IOCode<'U, 'Ok, 'Error>(fun sm ->
                if __useResumableCode then
                    let mutable awaiter = task.GetAwaiter()
                    let mutable __stack_fin = true
                    if not awaiter.IsCompleted then
                        let __stack_yield_fin = ResumableCode.Yield().Invoke(&sm)
                        __stack_fin <- __stack_yield_fin
                    if __stack_fin then
                        let result = awaiter.GetResult()
                        (continuation result).Invoke(&sm)
                    else
                        sm.Data.MethodBuilder.AwaitUnsafeOnCompleted(&awaiter, &sm)
                        false
                else
                    IOCatchBuilder.BindDynamic(&sm, task, continuation)
            )

        member inline this.ReturnFrom(task: Task<'T>) = this.Bind(task, (fun v -> this.Return(v)))
