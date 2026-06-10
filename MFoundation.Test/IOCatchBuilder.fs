namespace MFoundation.Test.IOCatchBuilder

open System.Threading.Tasks
open Testexp
open MFoundation
open MFoundation.Test

module CompilationCheck =
    let _: IO<Result<int, unit>, ExceptionError> = ioCatch {
        do! Error(Unchecked.defaultof<ExceptionError>)
        return! Unchecked.defaultof<Task<Result<int, unit>>>
    }

    let _: IO<unit, ExceptionError> = ioCatch {
        do! Error(Unchecked.defaultof<ExceptionError>)
        do! Unchecked.defaultof<ValueTask>
        do! Unchecked.defaultof<Task>
        let! _ = Unchecked.defaultof<ValueTask<int>>
        let! _ = Unchecked.defaultof<Task<int>>
        let! _ = Unchecked.defaultof<IO<int, ExceptionError>>
        return ()
    }


module ReturnFrom_IO =
    let private testFunc (m: ValueTask<'T>) : Result<'T, ExceptionError> = ioCatch { return! m } |> IO.wait

    [<Fact>]
    let Ok返却 () = testing {
        let! x = ArgGen.intRange 0 100
        let! result = test testFunc (ValueTask.FromResult(x))
        Assert.equal (Ok(x)) result
    }

    [<Fact>]
    let Error返却 () = testing {
        let! result = test testFunc (ValueTask.FromException<int>(exn ()))
        Assert.error result
    }


module Bind_TaskLike =
    let private testFunc (m: ValueTask<'T>) =
        let caller = Mock.call ()
        let result: Result<'T, ExceptionError> =
            ioCatch {
                let! x = m
                caller.Call()
                return x
            }
            |> IO.wait
        struct (result, caller)

    [<Fact>]
    let Ok評価後のコードは実行される () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (ValueTask.FromResult(x))
        Assert.equal (Ok(x)) result
        Assert.called caller
    }

    [<Fact>]
    let Error評価後のコードは実行されない () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (ValueTask.FromException<int>(exn ()))
        Assert.error result
        Assert.notCalled caller
    }


module Bind_Task =
    let private testFunc (m: Task<'T>) =
        let caller = Mock.call ()
        let result: Result<'T, ExceptionError> =
            ioCatch {
                let! x = m
                caller.Call()
                return x
            }
            |> IO.wait
        struct (result, caller)

    [<Fact>]
    let Ok評価後のコードは実行される () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (Task.FromResult(x))
        Assert.equal (Ok(x)) result
        Assert.called caller
    }

    [<Fact>]
    let Error評価後のコードは実行されない () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (Task.FromException<int>(exn ()))
        Assert.error result
        Assert.notCalled caller
    }
