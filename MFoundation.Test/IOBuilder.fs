namespace MFoundation.Test.IOBuilder

open Testexp
open MFoundation
open MFoundation.Test

module Return =
    let private testFunc x = io { return x } |> IO.wait

    [<Fact>]
    let 正常 () = testing {
        let! x = ArgGen.intRange 0 100
        test testFunc x ==> Assert.equal (Ok(x))
    }


module ReturnFrom_Result =
    let private testFunc (m: Result<'T, 'Error>) = io { return! m } |> IO.wait

    [<Fact>]
    let Ok返却 () = testing {
        let! x = ArgGen.intRange 0 100
        let m = Ok(x)
        test testFunc m ==> Assert.equal m
    }

    [<Fact>]
    let Error返却 () = testing {
        let! x = ArgGen.intRange 0 100
        let m = Error(x)
        test testFunc m ==> Assert.equal m
    }


module ReturnFrom_IO =
    let private testFunc (m: IO<'T, 'Error>) = io { return! m } |> IO.wait

    [<Fact>]
    let Ok返却 () = testing {
        let! x = ArgGen.intRange 0 100
        test testFunc (IO.ok x) ==> Assert.equal (Ok(x))
    }

    [<Fact>]
    let Error返却 () = testing {
        let! x = ArgGen.intRange 0 100
        test testFunc (IO.error x) ==> Assert.equal (Error(x))
    }


module TryFinally =
    let private testFunc (f: unit -> Result<'Ok, 'Error>) =
        let caller = Mock.call ()
        let result =
            try
                io {
                    try
                        return! f ()
                    finally
                        caller.Call()
                }
                |> IO.wait
            with _ ->
                Error(Unchecked.defaultof<_>)
        struct (result, caller)

    [<Fact>]
    let Ok返却時 () = testing {
        let! x = ArgGen.int
        let! result, caller = test testFunc (fun _ -> Ok(x))
        Assert.equal (Ok(x)) result
        Assert.called caller
    }

    [<Fact>]
    let Error返却時 () = testing {
        let! x = ArgGen.int
        let! result, caller = test testFunc (fun _ -> Error(x))
        Assert.equal (Error(x)) result
        Assert.called caller
    }

    [<Fact>]
    let 例外時 () = testing {
        let! x = ArgGen.int
        let! result, caller = test testFunc (fun _ -> failwith "test")
        Assert.equal (Error(0)) result
        Assert.called caller
    }


module Using =
    let private testFunc (f: unit -> Result<'Ok, 'Error>) =
        let caller = Mock.disposable ()
        let result =
            try
                io {
                    use! __ = Ok(caller)
                    return! f ()
                }
                |> IO.wait
            with _ ->
                Error(Unchecked.defaultof<_>)
        struct (result, caller)

    [<Fact>]
    let Ok返却時 () = testing {
        let! x = ArgGen.int
        let! result, caller = test testFunc (fun _ -> Ok(x))
        Assert.equal (Ok(x)) result
        Assert.called caller
    }

    [<Fact>]
    let Error返却時 () = testing {
        let! x = ArgGen.int
        let! result, caller = test testFunc (fun _ -> Error(x))
        Assert.equal (Error(x)) result
        Assert.called caller
    }

    [<Fact>]
    let 例外時 () = testing {
        let! x = ArgGen.int
        let! result, caller = test testFunc (fun _ -> failwith "test")
        Assert.equal (Error(0)) result
        Assert.called caller
    }


module Bind_Result =
    let private testFunc (m: Result<'T, 'Error>) =
        let caller = Mock.call ()
        let result =
            io {
                let! x = m
                caller.Call()
                return x
            }
            |> IO.wait
        struct (result, caller)

    [<Fact>]
    let Ok評価後のコードは実行される () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (Ok(x))
        Assert.equal (Ok(x)) result
        Assert.called caller
    }

    [<Fact>]
    let Error評価後のコードは実行されない () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (Error(x))
        Assert.equal (Error(x)) result
        Assert.notCalled caller
    }


module Bind_IO =
    let private testFunc (m: IO<'T, 'Error>) =
        let caller = Mock.call ()
        let result =
            io {
                let! x = m
                caller.Call()
                return x
            }
            |> IO.wait
        struct (result, caller)

    [<Fact>]
    let Ok評価後のコードは実行される () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (IO.ok x)
        Assert.equal (Ok(x)) result
        Assert.called caller
    }

    [<Fact>]
    let Error評価後のコードは実行されない () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (IO.error x)
        Assert.equal (Error(x)) result
        Assert.notCalled caller
    }


module Bind_IOWrap =
    let private testFunc (m: IO<'T, exn>) =
        let caller = Mock.call ()
        let result =
            io {
                let! x = m
                caller.Call()
                do! Error.annotate<ExceptionError>
                return x
            }
            |> IO.wait
        struct (result, caller)

    [<Fact>]
    let Ok評価後のコードは実行される () = testing {
        let! x = ArgGen.intRange 0 100
        let! result, caller = test testFunc (IO.ok x)
        Assert.equal (Ok(x)) result
        Assert.called caller
    }

    [<Fact>]
    let Error評価後のコードは実行されない () = testing {
        let! result, caller = test testFunc (IO.error (exn ()))
        Assert.error result
        Assert.notCalled caller
    }
