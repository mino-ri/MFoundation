module MFoundation.IO

open System.Threading.Tasks

let wait (io: IO<'T, 'Error>) = io.Result

let waitIgnore (io: IO<'T, 'Error>) = ignore io.Result

let inline wrapError (io1: IO<'T, 'Error1>) : IO<'T, 'Error2> = io {
    let! value = io1
    return! Result<'T, 'Error2>.Ok(value)
}

let ok (value: 'T) : IO<'T, 'Error> = ValueTask.FromResult(Ok(value))

let error (err: 'Error) : IO<'T, 'Error> = ValueTask.FromResult(Error(err))
