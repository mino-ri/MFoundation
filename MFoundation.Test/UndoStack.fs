namespace MFoundation.Test.UndoStack

open Testexp
open MFoundation
open MFoundation.Test
open System

module Helpers =
    let pops (stack: UndoStack<_>) popCount =
        for i = 1 to popCount do
            ignore (stack.PopUndo())


module New =
    let new1 capacity undoItems redoItems = UndoStack(capacity, undoItems, redoItems)

    let new2 capacity = UndoStack(capacity)

    let pushAll capacity (undoItems: 'T[]) (redoItems: 'T[]) =
        let stack = UndoStack<'T>(capacity)
        stack.PushUndoRange(undoItems)
        stack.PushUndoRange(redoItems)
        for i in 1 .. redoItems.Length do
            ignore (stack.PopUndo())
        stack


    [<Fact>]
    let 初期化値と内容が一致する () = testing {
        let! undoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 0 16)
        let! redoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 0 16)
        let! result = test new1 (32, undoItems, redoItems)
        Assert.sequentialEqual undoItems result.UndoItems
        Assert.sequentialEqual redoItems result.RedoItems
        Assert.equal result.Capacity 32
        Assert.equal result.UndoLength result.UndoItems.Count
        Assert.equal result.RedoLength result.RedoItems.Count
    }

    [<Fact>]
    let 初期化方法によらずに値が一致する () = testing {
        let! undoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 0 16)
        let! redoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 0 16)
        let! actual = test pushAll (32, undoItems, redoItems)
        Assert.equal (UndoStack(32, undoItems, redoItems)) actual
    }

    [<Fact>]
    let 負のCapacityで例外発生1 () = testing {
        let! capacity = ArgGen.intRange -32 -1
        test new1 (capacity, array.Empty(), array.Empty()) ==> Assert.thrown<ArgumentException>
    }

    [<Fact>]
    let 負のCapacityで例外発生2 () = testing {
        let! capacity = ArgGen.intRange -32 -1
        test new2 capacity ==> Assert.thrown<ArgumentException>
    }


module Equals =
    [<Fact>]
    let 初期化要素の一致性とStackの一致性が一致する () =
        let eq (a: UndoStack<byte>) b = a = b
        testing {
            let! items1 = 256, ArgGen.array (ArgGen.byteRange 0uy 1uy) (ArgGen.intRange 0 4)
            let! items2 = 256, ArgGen.array (ArgGen.byteRange 0uy 1uy) (ArgGen.intRange 0 4)
            let! equal = test eq (UndoStack(5, items1, array.Empty()), UndoStack(5, items2, array.Empty()))
            Assert.equal (items1 = items2) equal
        }

    [<Fact>]
    let 等しいオブジェクトのHashCodeは等しい () =
        let hashEq (a: UndoStack<byte>) b = a.GetHashCode() = b.GetHashCode()
        testing {
            let! items1 = 256, ArgGen.array (ArgGen.byteRange 0uy 1uy) (ArgGen.intRange 0 4)
            let! items2 = 256, ArgGen.array (ArgGen.byteRange 0uy 1uy) (ArgGen.intRange 0 4)
            let! equal = test hashEq (UndoStack(5, items1, array.Empty()), UndoStack(5, items2, array.Empty()))
            Assert.equal (items1 = items2) equal
        }

    [<Fact>]
    let 異なる型のオブジェクトと等しくない () =
        let eq (other: obj) = UndoStack(1).Equals(other)
        test eq 12 ==> Assert.isFalse


module PushUndo =
    let testFunc capacity undoItems redoItems pushItems =
        let stack = UndoStack(capacity, undoItems, redoItems)
        stack.PushUndoRange(pushItems)
        stack

    [<Fact>]
    let Pushした値が格納される () = testing {
        let! capacity = ArgGen.intRange 1 16
        let! items = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 0 capacity)
        let! result = test testFunc (capacity, array.Empty(), array.Empty(), items)
        Assert.sequentialEqual items result.UndoItems
        Assert.empty result.RedoItems
    }

    [<Fact>]
    let Capacityを超えると切り捨てられる () = testing {
        let! capacity = ArgGen.intRange 2 16
        let! items = ArgGen.array ArgGen.asciiChar (ArgGen.intRange (capacity + 1) (capacity + 16))
        let! result = test testFunc (capacity, array.Empty(), array.Empty(), items)
        Assert.sequentialEqual items[items.Length - capacity ..] result.UndoItems
        Assert.empty result.RedoItems
    }

    [<Fact>]
    let RedoStackが空になる () = testing {
        let! capacity = 8, ArgGen.intRange 2 32
        let! undoItems = 8, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 0 (capacity / 2))
        let! redoItems = 8, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 0 (capacity / 2))
        let! newItem = 8, ArgGen.asciiChar
        let! result = test testFunc (capacity, undoItems, redoItems, [ newItem ])
        Assert.sequentialEqual (Array.append undoItems [| newItem |]) result.UndoItems
        Assert.empty result.RedoItems
    }


module PeakUndo =
    let testFunc capacity undoItems redoItems = UndoStack<'T>(capacity, undoItems, redoItems).PeakUndo()

    [<Fact>]
    let 空の場合None () = testing {
        let! peak = test testFunc (1, array.Empty(), array.Empty())
        Assert.vnone peak
    }

    [<Fact>]
    let UndoItemsがない場合None () = testing {
        let! capacity = ArgGen.intRange 4 32
        let! redoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 2 capacity)
        let! peak = test testFunc (capacity, array.Empty(), redoItems)
        Assert.vnone peak
    }

    [<Fact>]
    let 値がある場合その値 () = testing {
        let! capacity = 16, ArgGen.intRange 4 32
        let! undoItems = 16, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 (capacity / 2))
        let! redoItems = 16, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 (capacity / 2))
        let! peak = test testFunc (capacity, undoItems, redoItems)
        Assert.equal (ValueSome(Array.last undoItems)) peak
    }


module PeakRedo =
    let testFunc capacity undoItems redoItems = UndoStack<'T>(capacity, undoItems, redoItems).PeakRedo()

    [<Fact>]
    let 空の場合None () = testing {
        let! peak = test testFunc (1, array.Empty(), array.Empty())
        Assert.vnone peak
    }

    [<Fact>]
    let RedoItemsがない場合None () = testing {
        let! capacity = ArgGen.intRange 4 32
        let! undoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 2 capacity)
        let! peak = test testFunc (capacity, undoItems, array.Empty())
        Assert.vnone peak
    }

    [<Fact>]
    let 値がある場合その値 () = testing {
        let! capacity = 16, ArgGen.intRange 4 32
        let! undoItems = 16, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 (capacity / 2))
        let! redoItems = 16, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 (capacity / 2))
        let! peak = test testFunc (capacity, undoItems, redoItems)
        Assert.equal (ValueSome(redoItems[0])) peak
    }


module PopUndo =
    let testFunc capacity undoItems redoItems =
        let stack = UndoStack<'T>(capacity, undoItems, redoItems)
        let item = stack.PopUndo()
        struct (stack, item)

    let testFunc2 capacity undoItems redoItems =
        let stack = UndoStack<'T>(capacity, undoItems, redoItems)
        let item1 = stack.PopUndo()
        let item2 = stack.PopUndo()
        struct (stack, item1, item2)

    [<Fact>]
    let 空の場合None () = testing {
        let! stack, popped = test testFunc (1, array.Empty(), array.Empty())
        Assert.empty stack.UndoItems
        Assert.empty stack.RedoItems
        Assert.equal ValueNone popped
    }

    [<Fact>]
    let UndoItemsがない場合None () = testing {
        let! capacity = ArgGen.intRange 4 32
        let! redoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 2 capacity)
        let! stack, popped = test testFunc (capacity, array.Empty(), redoItems)
        Assert.empty stack.UndoItems
        Assert.sequentialEqual redoItems stack.RedoItems
        Assert.vnone popped
    }

    [<Fact>]
    let Undoの内容がひとつRedoに移る () = testing {
        let! capacity = ArgGen.intRange 4 32
        let! items = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 capacity)
        let! stack, popped = test testFunc (capacity, items, array.Empty())
        Assert.equal (ValueSome(Array.last items)) popped
        Assert.sequentialEqual items[.. items.Length - 2] stack.UndoItems
        Assert.sequentialEqual items[items.Length - 1 ..] stack.RedoItems
    }

    [<Fact>]
    let 複数回Pop () = testing {
        let! stack, popped1, popped2 = test testFunc2 (10, [| 'a'; 'b'; 'c'; 'd' |], array.Empty())
        Assert.equal (ValueSome('d')) popped1
        Assert.equal (ValueSome('c')) popped2
        Assert.sequentialEqual [| 'a'; 'b' |] stack.UndoItems
        Assert.sequentialEqual [| 'c'; 'd' |] stack.RedoItems
    }


module PopRedo =
    let testFunc capacity undoItems redoItems =
        let stack = UndoStack<'T>(capacity, undoItems, redoItems)
        let item = stack.PopRedo()
        struct (stack, item)

    let testFunc2 capacity undoItems redoItems =
        let stack = UndoStack<'T>(capacity, undoItems, redoItems)
        let item1 = stack.PopRedo()
        let item2 = stack.PopRedo()
        struct (stack, item1, item2)

    [<Fact>]
    let 空の場合None () = testing {
        let! stack, popped = test testFunc (1, array.Empty(), array.Empty())
        Assert.empty stack.UndoItems
        Assert.empty stack.RedoItems
        Assert.equal ValueNone popped
    }

    [<Fact>]
    let UndoItemsがない場合None () = testing {
        let! capacity = ArgGen.intRange 4 32
        let! undoItems = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 2 capacity)
        let! stack, popped = test testFunc (capacity, undoItems, array.Empty())
        Assert.sequentialEqual undoItems stack.UndoItems
        Assert.empty stack.RedoItems
        Assert.vnone popped
    }

    [<Fact>]
    let Undoの内容がひとつRedoに移る () = testing {
        let! capacity = ArgGen.intRange 4 32
        let! items = ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 capacity)
        let! stack, popped = test testFunc (capacity, array.Empty(), items)
        Assert.equal (ValueSome(items[0])) popped
        Assert.sequentialEqual items[..0] stack.UndoItems
        Assert.sequentialEqual items[1..] stack.RedoItems
    }

    [<Fact>]
    let 複数回Pop () = testing {
        let! stack, popped1, popped2 = test testFunc2 (10, array.Empty(), [| 'a'; 'b'; 'c'; 'd' |])
        Assert.equal (ValueSome('a')) popped1
        Assert.equal (ValueSome('b')) popped2
        Assert.sequentialEqual [| 'a'; 'b' |] stack.UndoItems
        Assert.sequentialEqual [| 'c'; 'd' |] stack.RedoItems
    }


module Clear =
    let testFunc capacity undoItems redoItems =
        let stack = UndoStack<'T>(capacity, undoItems, redoItems)
        stack.Clear()
        stack

    [<Fact>]
    let 正常 () = testing {
        let! capacity = 16, ArgGen.intRange 4 32
        let! undoItems = 16, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 (capacity / 2))
        let! redoItems = 16, ArgGen.array ArgGen.asciiChar (ArgGen.intRange 1 (capacity / 2))
        let! stack = test testFunc (capacity, undoItems, redoItems)
        Assert.empty stack.UndoItems
        Assert.empty stack.RedoItems
    }
