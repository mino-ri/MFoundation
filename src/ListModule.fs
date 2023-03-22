module MFoundation.List

let vChoose (chooser: 'T -> 'U voption) (source: 'T list) = [
    for item in source do
        match chooser item with
        | ValueSome(value) -> yield value
        | ValueNone -> ()
]

let rChoose (chooser: 'T -> Result<'U, 'Error>) (source: 'T list) = [
    for item in source do
        match chooser item with
        | Ok(value) -> yield value
        | Error _ -> ()
]

let vTryHead (source: 'T list) =
    match source with
    | head :: _ -> ValueSome(head)
    | _ -> ValueNone

let rec vTryFind (predicate: 'T -> bool) (source: 'T list) =
    match source with
    | [] -> ValueNone
    | head :: _ when predicate head -> ValueSome(head)
    | _ :: tail -> vTryFind predicate tail

let rec vTryPick (chooser: 'T -> 'U voption) (source: 'T list) : 'U voption =
    match source with
    | [] -> ValueNone
    | head :: tail ->
        let value = chooser head
        if value.IsSome then value else vTryPick chooser tail
