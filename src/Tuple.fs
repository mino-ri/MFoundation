[<System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage>]
module MFoundation.Tuple

let inline r1of2 (x, _) = x
let inline r2of1 (_, x) = x

let inline r1of3 (x, _, _) = x
let inline r2of3 (_, x, _) = x
let inline r3of3 (_, _, x) = x

let inline r1of4 (x, _, _, _) = x
let inline r2of4 (_, x, _, _) = x
let inline r3of4 (_, _, x, _) = x
let inline r4of4 (_, _, _, x) = x

let inline r1of5 (x, _, _, _, _) = x
let inline r2of5 (_, x, _, _, _) = x
let inline r3of5 (_, _, x, _, _) = x
let inline r4of5 (_, _, _, x, _) = x
let inline r5of5 (_, _, _, _, x) = x

let inline r1of6 (x, _, _, _, _, _) = x
let inline r2of6 (_, x, _, _, _, _) = x
let inline r3of6 (_, _, x, _, _, _) = x
let inline r4of6 (_, _, _, x, _, _) = x
let inline r5of6 (_, _, _, _, x, _) = x
let inline r6of6 (_, _, _, _, _, x) = x

let inline r1of7 (x, _, _, _, _, _, _) = x
let inline r2of7 (_, x, _, _, _, _, _) = x
let inline r3of7 (_, _, x, _, _, _, _) = x
let inline r4of7 (_, _, _, x, _, _, _) = x
let inline r5of7 (_, _, _, _, x, _, _) = x
let inline r6of7 (_, _, _, _, _, x, _) = x
let inline r7of7 (_, _, _, _, _, _, x) = x

let inline r1of8 (x, _, _, _, _, _, _, _) = x
let inline r2of8 (_, x, _, _, _, _, _, _) = x
let inline r3of8 (_, _, x, _, _, _, _, _) = x
let inline r4of8 (_, _, _, x, _, _, _, _) = x
let inline r5of8 (_, _, _, _, x, _, _, _) = x
let inline r6of8 (_, _, _, _, _, x, _, _) = x
let inline r7of8 (_, _, _, _, _, _, x, _) = x
let inline r8of8 (_, _, _, _, _, _, _, x) = x

let inline v1of2 struct (x, _) = x
let inline v2of1 struct (_, x) = x
let inline v1of3 struct (x, _, _) = x
let inline v2of3 struct (_, x, _) = x
let inline v3of3 struct (_, _, x) = x
let inline v1of4 struct (x, _, _, _) = x
let inline v2of4 struct (_, x, _, _) = x
let inline v3of4 struct (_, _, x, _) = x
let inline v4of4 struct (_, _, _, x) = x
let inline v1of5 struct (x, _, _, _, _) = x
let inline v2of5 struct (_, x, _, _, _) = x
let inline v3of5 struct (_, _, x, _, _) = x
let inline v4of5 struct (_, _, _, x, _) = x
let inline v5of5 struct (_, _, _, _, x) = x
let inline v1of6 struct (x, _, _, _, _, _) = x
let inline v2of6 struct (_, x, _, _, _, _) = x
let inline v3of6 struct (_, _, x, _, _, _) = x
let inline v4of6 struct (_, _, _, x, _, _) = x
let inline v5of6 struct (_, _, _, _, x, _) = x
let inline v6of6 struct (_, _, _, _, _, x) = x
let inline v1of7 struct (x, _, _, _, _, _, _) = x
let inline v2of7 struct (_, x, _, _, _, _, _) = x
let inline v3of7 struct (_, _, x, _, _, _, _) = x
let inline v4of7 struct (_, _, _, x, _, _, _) = x
let inline v5of7 struct (_, _, _, _, x, _, _) = x
let inline v6of7 struct (_, _, _, _, _, x, _) = x
let inline v7of7 struct (_, _, _, _, _, _, x) = x
let inline v1of8 struct (x, _, _, _, _, _, _, _) = x
let inline v2of8 struct (_, x, _, _, _, _, _, _) = x
let inline v3of8 struct (_, _, x, _, _, _, _, _) = x
let inline v4of8 struct (_, _, _, x, _, _, _, _) = x
let inline v5of8 struct (_, _, _, _, x, _, _, _) = x
let inline v6of8 struct (_, _, _, _, _, x, _, _) = x
let inline v7of8 struct (_, _, _, _, _, _, x, _) = x
let inline v8of8 struct (_, _, _, _, _, _, _, x) = x
