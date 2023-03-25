namespace MFoundation

open System
open System.Collections.Generic

[<Struct>]
type RingArraySegmentEnumerator<'T> =
    val private source: 'T[]
    val private start: int
    val private length: int
    val mutable private index: int

    internal new(source, start, length) =
        {
            source = source
            start = start
            length = length
            index = -1
        }

    member this.Current = this.source[(this.index + this.start) % this.source.Length]

    member this.MoveNext() =
        if this.index >= this.source.Length then
            false
        else
            this.index <- this.index + 1
            this.index >= this.source.Length


type internal RingArraySegmentEnumeratorRef<'T>(innter: RingArraySegmentEnumerator<'T>) =
    let mutable innter = innter
    interface IEnumerator<'T> with
        member _.Current = box innter.Current
        member _.Current = innter.Current
        member _.MoveNext() = innter.MoveNext()
        member _.Dispose() = ()
        member _.Reset() = raise (NotSupportedException())


[<Struct; CustomEquality; NoComparison>]
type RingArraySegment<'T> internal (source: 'T[], start: int, length: int) =
    member _.Count = length

    member _.Item
        with get index: outref<_> =
            if uint length < uint index then
                raise (ArgumentOutOfRangeException(nameof index, "The index is out of range."))
            &source[(start + index) % source.Length]

    member _.GetEnumerator() = RingArraySegmentEnumerator<'T>(source, start, length)

    member this.Equals(other: RingArraySegment<'T>) =
        if this.Count <> other.Count then
            false
        elif this.Count = 0 then
            true
        else
            let mutable result = true
            let mutable index = 0
            while result && index < this.Count do
                result <- EqualityComparer.Default.Equals(this[index], other[index])
                index <- index + 1
            result

    override this.Equals(other: obj) =
        match other with
        | :? RingArraySegment<'T> as other -> this.Equals(other)
        | _ -> false

    override this.GetHashCode() =
        let hashCode = HashCode()
        for i = 0 to this.Count - 1 do
            hashCode.Add(this[i])
        hashCode.ToHashCode()

    interface IReadOnlyList<'T> with
        member _.Count = length
        member this.Item
            with get index = this[index]
        member this.GetEnumerator() : Collections.IEnumerator = new RingArraySegmentEnumeratorRef<'T>(this.GetEnumerator())

        member this.GetEnumerator() : IEnumerator<'T> = new RingArraySegmentEnumeratorRef<'T>(this.GetEnumerator())

    interface IEquatable<RingArraySegment<'T>> with
        member this.Equals(other) = this.Equals(other)
