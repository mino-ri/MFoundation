module MFoundation.Result

let forceOk (result: Result<'Ok, 'Error>) =
    match result with
    | Ok(ok) -> ok
    | Error _ -> failwith "値はOkでなければなりません。"

let ofOption value : Result<'T, _> =
    match value with
    | Some(v) -> Ok(v)
    | None -> Error(NoValueError())

let ofVOption value : Result<'T, _> =
    match value with
    | ValueSome(v) -> Ok(v)
    | ValueNone -> Error(NoValueError())

let inline wrapError (result: Result<'Ok, 'Error1>) : Result<'Ok, 'Error2> =
    match result with
    | Ok(value) -> Ok(value)
    | Error(error) -> Error(Error.wrap error)
