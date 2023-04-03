namespace MFoundation

open System.Diagnostics.CodeAnalysis

[<ExcludeFromCodeCoverage>]
type ValueOptionBuilder internal () =
    member inline _.Bind(m, f) =
        match m with
        | ValueSome(value) -> f value
        | ValueNone -> ValueNone

    member inline _.Bind(m, f) =
        match m with
        | Ok(value) -> f value
        | Error _ -> ValueNone

    member inline _.ReturnFrom(x: _ option) =
        match x with
        | Some(value) -> ValueSome(value)
        | None -> ValueNone

    member inline _.ReturnFrom(x: Result<_, _>) =
        match x with
        | Ok(value) -> ValueSome(value)
        | Error _ -> ValueNone

    member inline _.Combine(a, b) =
        match a with
        | ValueSome _ -> a
        | ValueNone -> b ()

    member inline _.Delay(f: unit -> _ voption) = f
    member inline _.Run(f: unit -> _ voption) = f ()
    member inline _.Zero() = ValueNone
    member inline _.Yield(x) = ValueSome(x)
    member inline _.Return(x) = ValueSome(x)
    member inline _.YieldFrom(x: _ voption) = x
    member inline _.ReturnFrom(x: _ voption) = x
