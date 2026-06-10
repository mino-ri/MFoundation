namespace MFoundation.Test

open Testexp
open MFoundation

type FactAttribute = Xunit.FactAttribute

module ArgGen =
    let vchoose (chooser: 'T -> 'U voption) (source: IArgumentGenerator<'T>) : IArgumentGenerator<'U> = argGen {
        let mutable result = ValueNone
        while result.IsNone do
            let! value = source
            result <- chooser value
        return result.Value
    }

    let rchoose (chooser: 'T -> Result<'U, 'Error>) (source: IArgumentGenerator<'T>) : IArgumentGenerator<'U> = argGen {
        let mutable result = Error(Unchecked.defaultof<_>)
        while Result.isError result do
            let! value = source
            result <- chooser value
        return Result.forceOk result
    }

    let undoStack (capacityGenerator: IArgumentGenerator<int>) (itemGenerator: IArgumentGenerator<'T>) = argGen {
        let! capacity = capacityGenerator
        let! undoItems = ArgGen.array itemGenerator (ArgGen.intRange 1 (capacity / 2))
        and! redoItems = ArgGen.array itemGenerator (ArgGen.intRange 1 (capacity / 2))
        return UndoStack(capacity, undoItems, redoItems)
    }
