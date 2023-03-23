namespace MFoundation

open System.Diagnostics


type IError =
    abstract member Message: string
    abstract member StackTrace: string


[<AllowNullLiteral>]
type ErrorAnnotation<'T> private () =
    class
    end


module Error =
    let getMessage (error: #IError) = error.Message

    let getStackTrace (error: #IError) = error.StackTrace

    let print (error: #IError) =
        Debug.Print(error.GetType().Name)
        Debug.Print(error.Message)
        Debug.Print(error.StackTrace)

    let inline wrap (error: ^T) : ^U = ((^T or ^U): (static member Wrap: ^T -> ^U) error)

    let inline annotate<'T> : ErrorAnnotation<'T> = null


[<AbstractClass>]
type ErrorBase(message: string) =
    let stackTrace = string (StackTrace(2))

    member _.Message = message
    member _.StackTrace = stackTrace

    interface IError with
        member _.Message = message
        member _.StackTrace = stackTrace


[<Sealed>]
type NoValueError() =
    inherit ErrorBase("値がありません。")


[<Sealed>]
type ValueNotFoundError(id: obj) =
    inherit ErrorBase($"キー%A{id}を持つ値がありません。")
    member _.Id = id


[<Sealed>]
type NegativeValueError() =
    inherit ErrorBase("0以下の値を正数型に設定できません。")


[<Sealed>]
type ZeroValueError() =
    inherit ErrorBase("ゼロ値を非ゼロ型に設定できません。")


[<Sealed>]
type ExceptionError(exn: exn, message: string) =
    new(exn: exn) = ExceptionError(exn, exn.Message)
    member _.Message = message
    member _.StackTrace = exn.StackTrace

    static member Wrap(exn: exn) = ExceptionError(exn)

    interface IError with
        member _.Message = message
        member _.StackTrace = exn.StackTrace


type IOError =
    | IOError of inner: ExceptionError

    member private this.InnerError: IError =
        match this with
        | IOError(error) -> error

    static member Wrap(exn: exn) = IOError(ExceptionError(exn))

    interface IError with
        member this.Message = this.InnerError.Message
        member this.StackTrace = this.InnerError.StackTrace
