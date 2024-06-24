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
    [<CompiledName("Create")>]
    let create (value: 'T) =
        if value <> Unchecked.defaultof<'T> then
            Ok(NotZero(value))
        else
            Error(ZeroValueError())

    [<CompiledName("Create")>]
    let int8 (value: int8) = create value
    [<CompiledName("Create")>]
    let int16 (value: int16) = create value
    [<CompiledName("Create")>]
    let int32 (value: int32) = create value
    [<CompiledName("Create")>]
    let int64 (value: int64) = create value
    [<CompiledName("Create")>]
    let uint8 (value: uint8) = create value
    [<CompiledName("Create")>]
    let uint16 (value: uint16) = create value
    [<CompiledName("Create")>]
    let uint32 (value: uint32) = create value
    [<CompiledName("Create")>]
    let uint64 (value: uint64) = create value
    [<CompiledName("Create")>]
    let float32 (value: float32) = create value
    [<CompiledName("Create")>]
    let float (value: float) = create value
    [<CompiledName("Create")>]
    let decimal (value: decimal) = create value
