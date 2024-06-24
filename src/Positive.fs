namespace MFoundation

[<Struct>]
type Positive<'T when 'T: struct> =
    private
    | Positive of 'T

    member this.Value = let (Positive(value)) = this in value

    static member inline op_Explicit(positive: Positive<_>) = int8 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = int16 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = int32 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = int64 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = uint8 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = uint16 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = uint32 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = uint64 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = float32 positive.Value
    static member inline op_Explicit(positive: Positive<_>) = float positive.Value
    static member inline op_Explicit(positive: Positive<_>) = decimal positive.Value


[<AutoOpen>]
module PositiveOperator =
    let (|Positive|) (value: Positive<'T>) = value.Value

    [<return: Struct>]
    let (|AsPositive|_|) (value: 'T) =
        if value > Unchecked.defaultof<'T> then
            ValueSome(Positive(value))
        else
            ValueNone


module Positive =
    [<CompiledName("Create")>]
    let create (value: 'T) =
        if value > Unchecked.defaultof<'T> then
            Ok(Positive(value))
        else
            Error(NegativeValueError())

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
