namespace MFoundation

open System.Diagnostics.CodeAnalysis

[<ExcludeFromCodeCoverage>]
type ExistsBuilder internal () =
    member inline _.Bind(m: 'T option, [<InlineIfLambda>] f: 'T -> bool) =
        match m with
        | None -> false
        | Some(v) -> f v

    member inline _.Bind(m: 'T voption, [<InlineIfLambda>] f: 'T -> bool) =
        match m with
        | ValueNone -> false
        | ValueSome(v) -> f v

    member inline _.Bind(m: Result<'T, 'Error>, [<InlineIfLambda>] f: 'T -> bool) =
        match m with
        | Error(_) -> false
        | Ok(v) -> f v

    member inline _.Bind(m: 'T list, f: 'T -> bool) = List.exists f m
    member inline _.Bind(m: 'T[], f: 'T -> bool) = Array.exists f m
    member inline _.Bind(m: seq<'T>, f: 'T -> bool) = Seq.exists f m
    member inline _.Zero() = false
    member inline _.Return(x: bool) = x
