namespace MFoundation

open System.Diagnostics.CodeAnalysis
open System.IO
open System.Runtime.InteropServices
open System.Text
open System.Text.Json
open System.Threading

type internal SysFile = System.IO.File

[<ExcludeFromCodeCoverage>]
type File =
    static member inline private CatchResult([<InlineIfLambda>] f: unit -> 'T) =
        try
            Ok(f ())
        with ex ->
            Error(IOError.Wrap(ex))

    static member Exsists(path: string) = SysFile.Exists(path)

    static member OpenRead(path: string) : Result<Stream, IOError> = File.CatchResult(fun () -> SysFile.OpenRead(path))

    static member Create(path: string) : Result<Stream, IOError> =
        File.CatchResult(fun () ->
            ignore <| Directory.CreateDirectory(Path.GetDirectoryName(path))
            SysFile.Create(path)
        )

    static member ReadJson
        (
            path: string,
            [<Optional; DefaultParameterValue(null: JsonSerializerOptions)>] options: JsonSerializerOptions,
            [<Optional; DefaultParameterValue(CancellationToken())>] cancellationToken
        ) : IO<'T, IOError> =
        ioCatch {
            use! stream = File.OpenRead(path)
            let! json = JsonSerializer.DeserializeAsync<'T>(stream, options, cancellationToken)
            return json
        }

    static member WriteJson
        (
            path: string,
            value: 'T,
            [<Optional; DefaultParameterValue(null: JsonSerializerOptions)>] options: JsonSerializerOptions,
            [<Optional; DefaultParameterValue(CancellationToken())>] cancellationToken
        ) : IO<unit, IOError> =
        ioCatch {
            ignore <| Directory.CreateDirectory(Path.GetDirectoryName(path))
            use! stream = File.Create(path)
            do! JsonSerializer.SerializeAsync(stream, value, options, cancellationToken)
        }

    static member ReadUtf8Text
        (path: string, [<Optional; DefaultParameterValue(CancellationToken())>] cancellationToken)
        : IO<string, IOError> =
        ioCatch { return! SysFile.ReadAllTextAsync(path, Encoding.UTF8, cancellationToken) }

    static member WriteUtf8Text
        (path: string, text: string, [<Optional; DefaultParameterValue(CancellationToken())>] cancellationToken)
        : IO<unit, IOError> =
        ioCatch { do! SysFile.WriteAllTextAsync(path, text, cancellationToken) }
