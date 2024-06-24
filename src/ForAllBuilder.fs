namespace MFoundation

open System.Diagnostics.CodeAnalysis

[<ExcludeFromCodeCoverage>]
type ForAllBuilder internal () =
    member inline _.Bind(m: 'T option, [<InlineIfLambda>] f: 'T -> bool) =
        match m with
        | None -> true
        | Some(v) -> f v

    member inline _.Bind(m: 'T voption, [<InlineIfLambda>] f: 'T -> bool) =
        match m with
        | ValueNone -> true
        | ValueSome(v) -> f v

    member inline _.Bind(m: Result<'T, 'Error>, [<InlineIfLambda>] f: 'T -> bool) =
        match m with
        | Error(_) -> true
        | Ok(v) -> f v

    member inline _.Bind(m: 'T list, f: 'T -> bool) = List.forall f m
    member inline _.Bind(m: 'T[], f: 'T -> bool) = Array.forall f m
    member inline _.Bind(m: seq<'T>, f: 'T -> bool) = Seq.forall f m
    member inline _.Zero() = true
    member inline _.Return(x: bool) = x
