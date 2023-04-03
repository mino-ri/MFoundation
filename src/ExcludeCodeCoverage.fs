namespace MFoundation

open System.Diagnostics.CodeAnalysis
open System.Runtime.CompilerServices

#if MFTest
[<assembly: InternalsVisibleTo("MFoundation.Test")>]
#else
[<assembly: ExcludeFromCodeCoverage>]
#endif
do ()
