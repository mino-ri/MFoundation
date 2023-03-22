namespace MFoundation

[<Struct>]
type NotZero<'T when 'T: struct> =
    private
    | NotZero of 'T

    member this.Value = let (NotZero(value)) = this in value

    static member inline op_Explicit(positive: NotZero<_>) = int8 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = int16 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = int32 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = int64 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = uint8 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = uint16 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = uint32 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = uint64 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = float32 positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = float positive.Value
    static member inline op_Explicit(positive: NotZero<_>) = decimal positive.Value


[<AutoOpen>]
module NotZeroOperator =
    let (|NotZero|) (value: NotZero<'T>) = value.Value

    [<return: Struct>]
    let (|AsNotZero|_|) (value: 'T) =
        if value > Unchecked.defaultof<'T> then
            ValueSome(NotZero(value))
        else
            ValueNone


module NotZero =
    let create (value: 'T) =
        if value <> Unchecked.defaultof<'T> then
            Ok(NotZero(value))
        else
            Error(ZeroValueError())

    let int8 (value: int) = create value
    let int16 (value: uint) = create value
    let int32 (value: float32) = create value
    let int64 (value: float) = create value
    let uint8 (value: float) = create value
    let uint16 (value: float) = create value
    let uint32 (value: float) = create value
    let uint64 (value: float) = create value
    let float32 (value: float) = create value
    let float (value: float) = create value
    let decimal (value: float) = create value
