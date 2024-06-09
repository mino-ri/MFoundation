namespace MFoundation

open System.Diagnostics.CodeAnalysis

[<ExcludeFromCodeCoverage>]
type ResultBuilder() =
    member inline _.Zero() = Ok()
    member inline _.Return(value: 'T) = Ok(value)
    member inline _.ReturnFrom(value: Result<'T, 'Error>) = value
    member inline _.Delay([<InlineIfLambda>] f: unit -> Result<'T, 'Error>) = f
    member inline _.Run([<InlineIfLambda>] f: unit -> Result<'T, 'Error>) = f ()

    member inline _.TryWith([<InlineIfLambda>] body: unit -> Result<'T, 'Error>, [<InlineIfLambda>] catch: 'Error -> Result<'T, 'Error>) =
        match body () with
        | Ok(ok) -> Ok(ok)
        | Error(error) -> catch error


[<AutoOpen; ExcludeFromCodeCoverage>]
module BuildersPriority2 =
    type ResultBuilder with
        member inline _.Bind(m: Result<'T, 'InnerError>, [<InlineIfLambda>] f: 'T -> Result<'U, 'Error>) =
            match m with
            | Ok(value) -> f value
            | Error(error) -> Error(Error.wrap error)

        member inline _.BindReturn(m: Result<'T, 'InnerError>, [<InlineIfLambda>] f: 'T -> 'U) : Result<'U, 'Error> =
            match m with
            | Ok(value) -> Ok(f value)
            | Error(error) -> Error(Error.wrap error)


[<AutoOpen; ExcludeFromCodeCoverage>]
module BuildersPriority1 =
    type ResultBuilder with
        member inline _.Bind(m: Result<'T, 'Error>, [<InlineIfLambda>] f: 'T -> Result<'U, 'Error>) =
            match m with
            | Ok(value) -> f value
            | Error(error) -> Error(error)

        member inline _.Using(resource: 'R when 'R: (member Dispose: unit -> unit), [<InlineIfLambda>] f: 'R -> Result<'U, 'Error>) =
            try
                f resource
            finally
                resource.Dispose()

        member inline _.BindReturn(m: Result<'T, 'Error>, [<InlineIfLambda>] f: 'T -> 'U) =
            match m with
            | Ok(value) -> Ok(f value)
            | Error(error) -> Error(error)

        member inline _.Bind(_: ErrorAnnotation<'Error>, [<InlineIfLambda>] continuation: unit -> Result<'T, 'Error>) = continuation ()

        member inline _.BindReturn(_: ErrorAnnotation<'Error>, [<InlineIfLambda>] continuation: unit -> 'T) : Result<'T, 'Error> =
            Ok(continuation ())
