namespace MFoundation

open System.Diagnostics.CodeAnalysis


[<ExcludeFromCodeCoverage>]
type IterBuilder internal () =
    member inline _.Bind(m, [<InlineIfLambda>] f) =
        match m with
        | None -> ()
        | Some(value) -> f value

    member inline _.Bind(m, [<InlineIfLambda>] f) =
        match m with
        | ValueNone -> ()
        | ValueSome(value) -> f value

    member inline _.Bind(m, [<InlineIfLambda>] f) =
        match m with
        | Error(_) -> ()
        | Ok(value) -> f value

    member inline _.Bind(m, [<InlineIfLambda>] f) = List.iter f m
    member inline _.Bind(m, [<InlineIfLambda>] f) = Array.iter f m
    member inline _.Bind(m, [<InlineIfLambda>] f) = Seq.iter f m
    member inline _.Zero() = ()
