module MFoundation.Result

[<CompiledName("ForceOk")>]
let forceOk (result: Result<'Ok, 'Error>) =
    match result with
    | Ok(ok) -> ok
    | Error _ -> failwith "値はOkでなければなりません。"

[<CompiledName("FromOption")>]
let ofOption value : Result<'T, _> =
    match value with
    | Some(v) -> Ok(v)
    | None -> Error(NoValueError())

[<CompiledName("FromValueOption")>]
let ofVOption value : Result<'T, _> =
    match value with
    | ValueSome(v) -> Ok(v)
    | ValueNone -> Error(NoValueError())

[<CompiledName("WrapError")>]
let inline wrapError (result: Result<'Ok, 'Error1>) : Result<'Ok, 'Error2> =
    match result with
    | Ok(value) -> Ok(value)
    | Error(error) -> Error(Error.wrap error)
