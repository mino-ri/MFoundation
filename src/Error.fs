namespace MFoundation

open System
open System.IO
open System.Text.Json
open System.Diagnostics
open System.Diagnostics.CodeAnalysis


type IError =
    interface
        abstract member Message: string
        abstract member StackTrace: string

        static member Wrap(error: #IError) = error :> IError
    end

[<AllowNullLiteral; ExcludeFromCodeCoverage>]
type ErrorAnnotation<'T> private () = class end

[<ExcludeFromCodeCoverage>]
module Error =
    [<CompiledName("GetMessage")>]
    let getMessage (error: #IError) = error.Message

    [<CompiledName("GetStackTrace")>]
    let getStackTrace (error: #IError) = error.StackTrace

    [<CompiledName("Print")>]
    let print (error: #IError) =
        Debug.Print(error.GetType().Name)
        Debug.Print(error.Message)
        Debug.Print(error.StackTrace)

    [<CompiledName("Wrap")>]
    let inline wrap (error: ^T) : ^U = ((^T or ^U): (static member Wrap: ^T -> ^U) error)

    [<CompiledName("Annotate")>]
    let inline annotate<'T> : ErrorAnnotation<'T> = null


[<AbstractClass; ExcludeFromCodeCoverage>]
type ErrorBase(message: string) =
    let stackTrace = string (StackTrace(2))

    member _.Message = message
    member _.StackTrace = stackTrace

    interface IError with
        member _.Message = message
        member _.StackTrace = stackTrace


[<Sealed; ExcludeFromCodeCoverage>]
type NoValueError() =
    inherit ErrorBase("値がありません。")


[<Sealed; ExcludeFromCodeCoverage>]
type ValueNotFoundError(id: obj) =
    inherit ErrorBase($"キー%A{id}を持つ値がありません。")
    member _.Id = id


[<Sealed; ExcludeFromCodeCoverage>]
type NegativeValueError() =
    inherit ErrorBase("0以下の値を正数型に設定できません。")


[<Sealed; ExcludeFromCodeCoverage>]
type ZeroValueError() =
    inherit ErrorBase("ゼロ値を非ゼロ型に設定できません。")


[<Sealed; ExcludeFromCodeCoverage>]
type ExceptionError(exn: exn, message: string) =
    new(exn: exn) = ExceptionError(exn, exn.Message)
    member _.Message = message
    member _.StackTrace = exn.StackTrace

    static member Wrap(exn: exn) = ExceptionError(exn)

    interface IError with
        member _.Message = message
        member _.StackTrace = exn.StackTrace


[<RequireQualifiedAccess; ExcludeFromCodeCoverage>]
type IOError =
    | Argument of exn
    | ResourceNotFound of exn
    | AccessDenied of exn
    | Format of exn
    | IO of exn
    | Unknown of exn

    member this.Exception =
        match this with
        | Argument(ex) -> ex
        | ResourceNotFound(ex) -> ex
        | AccessDenied(ex) -> ex
        | IO(ex) -> ex
        | Format(ex) -> ex
        | Unknown(ex) -> ex

    member this.CanRetry =
        match this with
        | ResourceNotFound _
        | AccessDenied _
        | IO _ -> true
        | Argument _
        | Format _
        | Unknown _ -> false

    static member Wrap(ex: exn) =
        match ex with
        | :? ArgumentException
        | :? ArgumentNullException
        | :? ArgumentOutOfRangeException
        | :? PathTooLongException
        | :? NotSupportedException -> Argument(ex)
        | :? DirectoryNotFoundException
        | :? FileNotFoundException -> ResourceNotFound(ex)
        | :? UnauthorizedAccessException -> AccessDenied(ex)
        | :? JsonException
        | :? FormatException -> Format(ex)
        | :? IOException -> IO(ex)
        | _ -> Unknown(ex)

    interface IError with
        member this.Message = this.Exception.Message
        member this.StackTrace = this.Exception.StackTrace
