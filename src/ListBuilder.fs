namespace MFoundation

open System.Diagnostics.CodeAnalysis

[<AbstractClass; ExcludeFromCodeCoverage>]
type ListBuilderBase internal () =
    member inline _.Bind(m: 'T list, [<InlineIfLambda>] f: 'T -> 'U list -> 'U list) = fun (lst: 'U list) -> List.foldBack f m lst

    member inline _.Bind(m: 'T voption, [<InlineIfLambda>] f: 'T -> 'U list -> 'U list) =
        fun (lst: 'U list) ->
            match m with
            | ValueSome(value) -> f value lst
            | ValueNone -> lst

    member inline _.Bind(m: 'T option, [<InlineIfLambda>] f: 'T -> 'U list -> 'U list) =
        fun (lst: 'U list) ->
            match m with
            | Some(value) -> f value lst
            | None -> lst

    member inline _.Bind(m: Result<'T, 'Error>, [<InlineIfLambda>] f: 'T -> 'U list -> 'U list) =
        fun (lst: 'U list) ->
            match m with
            | Ok(value) -> f value lst
            | Error _ -> lst

    member inline _.Yield(a: 'T) = fun (lst: 'T list) -> a :: lst

    member inline _.YieldFrom(m: 'T list) = fun (lst: 'T list) -> m @ lst

    member inline _.YieldFrom(m: 'T voption) =
        fun (lst: 'T list) ->
            match m with
            | ValueSome(value) -> value :: lst
            | ValueNone -> lst

    member inline _.YieldFrom(m: 'T option) =
        fun (lst: 'T list) ->
            match m with
            | Some(value) -> value :: lst
            | None -> lst

    member inline _.YieldFrom(m: Result<'T, 'Error>) =
        fun (lst: 'T list) ->
            match m with
            | Ok(value) -> value :: lst
            | Error _ -> lst

    member inline _.Zero() = fun (lst: 'T list) -> lst

    member inline _.Combine([<InlineIfLambda>] a: 'T list -> 'T list, [<InlineIfLambda>] b: unit -> 'T list -> 'T list) =
        fun (lst: 'T list) -> a (b () lst)

    member inline _.Delay([<InlineIfLambda>] f: unit -> 'T list -> 'T list) = f


[<ExcludeFromCodeCoverage>]
type ListAppenderBuilder internal () =
    inherit ListBuilderBase()
    member inline _.Run([<InlineIfLambda>] f: unit -> 'T list -> 'T list) = fun lst -> f () lst


[<ExcludeFromCodeCoverage>]
type ListBuilder internal () =
    inherit ListBuilderBase()
    member inline _.Run([<InlineIfLambda>] f: unit -> 'T list -> 'T list) = f () []
