namespace MFoundation

open System
open System.Diagnostics.CodeAnalysis


type UndoStack<'T> private (storage: 'T[], peakIndex: int, undoLength: int, redoLength: int) =
    let capacity = storage.Length
    let mutable peakIndex = peakIndex
    let mutable undoLength = undoLength
    let mutable redoLength = redoLength

    new(capacity: int) =
        if capacity <= 0 then
            invalidArg (nameof capacity) "capacity must be over than 0."
        UndoStack(Array.zeroCreate<'T> capacity, 0, 0, 0)

    new(capacity: int, undoItems: 'T[], redoItems: 'T[]) =
        if capacity <= undoItems.Length + redoItems.Length then
            invalidArg (nameof capacity) "capacity is not enough."
        let storage = Array.zeroCreate<'T> capacity
        undoItems.CopyTo(storage, 0)
        redoItems.CopyTo(storage, undoItems.Length)
        UndoStack(storage, undoItems.Length, undoItems.Length, redoItems.Length)

    member _.Capacity = capacity

    member _.UndoLength = undoLength

    member _.RedoLength = redoLength

    member _.UndoItems =
        let start = (capacity + peakIndex - undoLength) % capacity
        RingArraySegment<'T>(storage, start, undoLength)

    member _.RedoItems = RingArraySegment<'T>(storage, peakIndex, redoLength)

    member private _.MoveNext() =
        peakIndex <- (peakIndex + 1) % capacity
        undoLength <- min (undoLength + 1) capacity
        redoLength <- max (redoLength - 1) 0

    member private _.MovePrev() =
        peakIndex <- (peakIndex + capacity - 1) % capacity
        undoLength <- max (undoLength - 1) 0
        redoLength <- min (redoLength + 1) capacity

    member _.Clear() =
        peakIndex <- 0
        undoLength <- 0
        redoLength <- 0

    member this.PushUndo(item: 'T) =
        storage[peakIndex] <- item
        this.MoveNext()
        redoLength <- 0

    member this.PushUndoRange(items: seq<'T>) =
        for item in items do
            this.PushUndo(item)

    member this.PopUndo() =
        if undoLength = 0 then
            ValueNone
        else
            this.MovePrev()
            ValueSome(storage[peakIndex])

    member this.PopRedo() =
        if redoLength = 0 then
            ValueNone
        else
            let item = storage[peakIndex]
            this.MoveNext()
            ValueSome(item)

    member _.PeakUndo() =
        if undoLength = 0 then
            ValueNone
        else
            ValueSome(storage[(peakIndex - 1 + capacity) % capacity])

    member _.PeakRedo() =
        if redoLength = 0 then
            ValueNone
        else
            ValueSome(storage[peakIndex])

    member this.Equals(other: UndoStack<'T>) = this.UndoItems = other.UndoItems && this.RedoItems = other.RedoItems

    override this.Equals(other: obj) =
        match other with
        | :? UndoStack<'T> as other -> this.Equals(other)
        | _ -> false

    override this.GetHashCode() = hash (this.UndoItems, this.RedoItems)

    [<ExcludeFromCodeCoverage>]
    override this.ToString() =
        let undoText = this.UndoItems |> Seq.map string |> String.concat " "
        let redoText = this.RedoItems |> Seq.map string |> String.concat " "
        $"[ %s{undoText} | %s{redoText} ]"

    interface IEquatable<UndoStack<'T>> with
        [<ExcludeFromCodeCoverage>]
        member this.Equals(other) = this.Equals(other)
