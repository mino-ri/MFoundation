[<AutoOpen>]
module MFoundation.Operators

[<CompiledName("Exists")>]
let exists = ExistsBuilder()

[<CompiledName("ForAll")>]
let forall = ForAllBuilder()

[<CompiledName("Result")>]
let result = ResultBuilder()

[<CompiledName("Iter")>]
let iter = IterBuilder()

[<CompiledName("VOption")>]
let voption = ValueOptionBuilder()

[<CompiledName("IO")>]
let io = IOBuilder()

[<CompiledName("IOCatch")>]
let ioCatch = IOCatchBuilder()

[<CompiledName("List")>]
let list = ListBuilder()

[<CompiledName("ListAppender")>]
let listAppender = ListAppenderBuilder()
