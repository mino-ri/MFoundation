namespace MFoundation

open System
open System.Diagnostics
open System.Diagnostics.CodeAnalysis
open System.Text
open System.Threading.Tasks

[<Sealed; ExcludeFromCodeCoverage>]
type ExitCodeError(exitCode: int) =
    inherit ErrorBase($"プロセスが終了コード:{exitCode}で終了しました。")
    member _.ExitCode = exitCode


type StdErrError(exitCode: int, stdErr: string) =
    inherit ErrorBase(stdErr)
    member _.ExitCode = exitCode


[<RequireQualifiedAccess>]
type CommandError =
    | ExitCode of ExitCodeError
    | StdErr of StdErrError
    | Exception of ExceptionError

    static member Wrap(exn: exn) = Exception(ExceptionError(exn))

    member private this.InnerError: IError =
        match this with
        | ExitCode(inner) -> inner
        | StdErr(inner) -> inner
        | Exception(inner) -> inner

    interface IError with
        member this.Message = this.InnerError.Message
        member this.StackTrace = this.InnerError.StackTrace


type CommandOptions() =
    member val Input: string voption = ValueNone with get, set
    member val HandleStdErr: bool = false with get, set


[<AbstractClass; Sealed>]
type Command() =
    static let defaultOptions = CommandOptions(Input = ValueNone, HandleStdErr = false)
    static let noErrorTask = Task.FromResult("")

    static let createProcess name args workingDictionary getOutput (options: CommandOptions) =
        let startInfo =
            ProcessStartInfo(
                FileName = name,
                Arguments = args,
                WorkingDirectory = workingDictionary,
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = getOutput,
                RedirectStandardError = options.HandleStdErr,
                RedirectStandardInput = options.Input.IsSome
            )
        if startInfo.RedirectStandardOutput then
            startInfo.StandardOutputEncoding <- Encoding.UTF8
        if startInfo.RedirectStandardError then
            startInfo.StandardErrorEncoding <- Encoding.UTF8
        if startInfo.RedirectStandardInput then
            startInfo.StandardInputEncoding <- Encoding.UTF8
        new Process(StartInfo = startInfo)

    static let inputToProcess (proc: Process) (options: CommandOptions) =
        match options.Input with
        | ValueSome(s) -> proc.StandardInput.WriteAsync(s)
        | ValueNone -> Task.CompletedTask

    static let readStdErr (proc: Process) (options: CommandOptions) =
        if options.HandleStdErr then
            proc.StandardError.ReadToEndAsync()
        else
            noErrorTask

    static let handleResult (output: 'T) (error: string) (exitCode: int) =
        if not (String.IsNullOrWhiteSpace(error)) then
            Error(CommandError.StdErr(StdErrError(exitCode, error)))
        elif exitCode <> 0 then
            Error(CommandError.ExitCode(ExitCodeError(exitCode)))
        else
            Ok(output)

    static member Exec(name, args, workingDictionary, options: CommandOptions) = ioCatch {
        use proc = createProcess name args workingDictionary false options
        ignore <| proc.Start()
        let inputTask = inputToProcess proc options
        let errorTask = readStdErr proc options
        do! Task.WhenAll(inputTask, errorTask, proc.WaitForExitAsync()).ConfigureAwait(false)
        return! handleResult () errorTask.Result proc.ExitCode
    }

    static member Exec(name, args, workingDictionary) = Command.Exec(name, args, workingDictionary, defaultOptions)

    static member Exec(name, args) = Command.Exec(name, args, "", defaultOptions)

    static member Get(name, args, workingDictionary, options: CommandOptions) = ioCatch {
        use proc = createProcess name args workingDictionary true options
        ignore <| proc.Start()
        let inputTask = inputToProcess proc options
        let errorTask = readStdErr proc options
        let outputTask = proc.StandardOutput.ReadToEndAsync()
        do! Task.WhenAll(inputTask, outputTask, errorTask, proc.WaitForExitAsync()).ConfigureAwait(false)
        return! handleResult outputTask.Result errorTask.Result proc.ExitCode
    }

    static member Get(name, args, workingDictionary) = Command.Get(name, args, workingDictionary, defaultOptions)

    static member Get(name, args) = Command.Get(name, args, "", defaultOptions)
