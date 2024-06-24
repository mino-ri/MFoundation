module MFoundation.IO

open System.Threading.Tasks

[<CompiledName("Wait")>]
let wait (io: IO<'T, 'Error>) = io.Result

[<CompiledName("WaitIngore")>]
let waitIgnore (io: IO<'T, 'Error>) = ignore io.Result

[<CompiledName("WrapError")>]
let inline wrapError (io1: IO<'T, 'Error1>) : IO<'T, 'Error2> = io {
    let! value = io1
    return! Result<'T, 'Error2>.Ok(value)
}

[<CompiledName("Ok")>]
let ok (value: 'T) : IO<'T, 'Error> = ValueTask.FromResult(Ok(value))

[<CompiledName("Error")>]
let error (err: 'Error) : IO<'T, 'Error> = ValueTask.FromResult(Error(err))
