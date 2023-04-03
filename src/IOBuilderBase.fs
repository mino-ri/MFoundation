namespace MFoundation

open System
open System.Diagnostics.CodeAnalysis
open System.Runtime.CompilerServices
open Microsoft.FSharp.Core.CompilerServices

[<ExcludeFromCodeCoverage>]
module IOBuilderTypes =
    [<Struct; NoComparison; NoEquality>]
    type IOStateMachineData<'T, 'Error> =
        [<DefaultValue(false)>]
        val mutable Result: Result<'T, 'Error>

        [<DefaultValue(false)>]
        val mutable MethodBuilder: AsyncValueTaskMethodBuilder<Result<'T, 'Error>>


    type IOStateMachine<'Ok, 'Error> = ResumableStateMachine<IOStateMachineData<'Ok, 'Error>>
    type IOResumptionFunc<'Ok, 'Error> = ResumptionFunc<IOStateMachineData<'Ok, 'Error>>
    type IOResumptionDynamicInfo<'Ok, 'Error> = ResumptionDynamicInfo<IOStateMachineData<'Ok, 'Error>>
    type IOCode<'T, 'Ok, 'Error> = ResumableCode<IOStateMachineData<'Ok, 'Error>, 'T>


    type Tasklike<'TaskLike, 'Awaiter, 'Result
        when 'TaskLike: (member GetAwaiter: unit -> 'Awaiter)
        and 'Awaiter :> ICriticalNotifyCompletion
        and 'Awaiter: (member IsCompleted: bool with get)
        and 'Awaiter: (member GetResult: unit -> 'Result)> = 'TaskLike


open IOBuilderTypes

[<ExcludeFromCodeCoverage>]
type IOBuilderBase internal () =
    member inline _.Delay(f: unit -> IOCode<'T, 'Ok, 'Error>) : IOCode<'T, 'Ok, 'Error> = ResumableCode.Delay(f)

    member inline _.Combine(code1: IOCode<unit, 'Ok, 'Error>, code2: IOCode<'T, 'Ok, 'Error>) : IOCode<'T, 'Ok, 'Error> =
        ResumableCode.Combine(code1, code2)

    member inline _.TryFinally(body: IOCode<'T, 'Ok, 'Error>, [<InlineIfLambda>] compensation: unit -> unit) : IOCode<'T, 'Ok, 'Error> =
        ResumableCode.TryFinally(
            body,
            ResumableCode<_, _>(fun _ ->
                compensation ()
                true
            )
        )

    member inline _.Using(resource: 'R, body: 'R -> IOCode<'T, 'Ok, 'Error>) : IOCode<'T, 'Ok, 'Error> when 'R :> IDisposable =
        ResumableCode.Using(resource, body)

    member inline _.Return(value: 'T) =
        IOCode<'T, 'T, 'Error>(fun sm ->
            sm.Data.Result <- Ok(value)
            true
        )

    member inline _.Zero() : IOCode<unit, 'Ok, 'Error> = ResumableCode.Zero()


[<AutoOpen; ExcludeFromCodeCoverage>]
module IOBuilderBaseExtensions2 =
    type IOBuilderBase with
        [<NoEagerConstraintApplication>]
        member inline _.Bind(result: Result<'T, 'InnerError>, continuation: 'T -> IOCode<'U, 'Ok, 'Error>) =
            IOCode<'U, 'Ok, 'Error>(fun sm ->
                match result with
                | Error(error) ->
                    sm.Data.Result <- Error(Error.wrap error)
                    true
                | Ok(result) -> (continuation result).Invoke(&sm)
            )


[<AutoOpen; ExcludeFromCodeCoverage>]
module IOBuilderBaseExtensions1 =
    type IOBuilderBase with
        member inline _.Bind(_: ErrorAnnotation<'Error>, continuation: unit -> IOCode<'T, 'Ok, 'Error>) =
            IOCode<'T, 'Ok, 'Error>(fun sm -> (continuation ()).Invoke(&sm))


        member inline _.Bind(result: Result<'T, 'Error>, continuation: 'T -> IOCode<'U, 'Ok, 'Error>) =
            IOCode<'U, 'Ok, 'Error>(fun sm ->
                match result with
                | Error(error) ->
                    sm.Data.Result <- Error(error)
                    true
                | Ok(result) -> (continuation result).Invoke(&sm)
            )

        member inline _.ReturnFrom(result: Result<'T, 'Error>) =
            IOCode<'T, 'T, 'Error>(fun sm ->
                sm.Data.Result <- result
                true
            )
