module MFoundation.Seq

[<CompiledName("AsArray")>]
let asArray (source: seq<'T>) =
    match source with
    | :? ('T[]) as ar -> ar
    | _ -> Array.ofSeq source

[<CompiledName("AsList")>]
let asList (source: seq<'T>) =
    match source with
    | :? ('T list) as lst -> lst
    | _ -> List.ofSeq source

[<CompiledName("Choose")>]
let vChoose (chooser: 'T -> 'U voption) (source: seq<'T>) = seq {
    for item in source do
        match chooser item with
        | ValueSome(value) -> yield value
        | ValueNone -> ()
}

[<CompiledName("Choose")>]
let rChoose (chooser: 'T -> Result<'U, 'Error>) (source: seq<'T>) = seq {
    for item in source do
        match chooser item with
        | Ok(value) -> yield value
        | Error _ -> ()
}

[<CompiledName("ValueIndexed")>]
let vIndexed (sequence: seq<'T>) = seq {
    let mutable i = 0
    for item in sequence do
        struct (i, item)
        i <- i + 1
}

[<CompiledName("ValueTryFind")>]
let vTryFind (predicate: 'T -> bool) (source: seq<'T>) : 'T voption =
    let mutable result = ValueNone
    use enumerator = source.GetEnumerator()
    while result.IsNone && enumerator.MoveNext() do
        let value = enumerator.Current
        if predicate value then
            result <- ValueSome(value)
    result

[<CompiledName("ValueTryPick")>]
let vTryPick (chooser: 'T -> 'U voption) (source: seq<'T>) : 'U voption =
    let mutable result = ValueNone
    use enumerator = source.GetEnumerator()
    while result.IsNone && enumerator.MoveNext() do
        result <- chooser enumerator.Current
    result

[<CompiledName("Switch")>]
let vSwitch (source: seq<'T voption>) : seq<'T> voption =
    let result = ResizeArray()
    use enumerator = source.GetEnumerator()
    let mutable hasNone = false
    while not hasNone && enumerator.MoveNext() do
        match enumerator.Current with
        | ValueSome(value) -> result.Add(value)
        | ValueNone -> hasNone <- true
    if hasNone then ValueNone else ValueSome(result)

[<CompiledName("Switch")>]
let rSwitch (source: seq<Result<'Ok, 'Error>>) : Result<seq<'Ok>, 'Error> =
    let result = ResizeArray()
    use enumerator = source.GetEnumerator()
    let mutable foundError = ValueNone
    while foundError.IsNone && enumerator.MoveNext() do
        match enumerator.Current with
        | Ok(value) -> result.Add(value)
        | Error(error) -> foundError <- ValueSome(error)
    match foundError with
    | ValueSome(error) -> Error(error)
    | ValueNone -> Ok(result)
