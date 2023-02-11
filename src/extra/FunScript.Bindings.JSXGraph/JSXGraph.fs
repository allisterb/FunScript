namespace FunScript.Bindings.JSXGraph

open FunScript
open FunScript.Bindings

[<JS;RequireQualifiedAccess>]
module JXG =
    type JSXGraph() =
        [<Emit("JXG.JSXGraph.initBoard({0}, {1})")>]
        static member initBoard(dx:string, attr:BoardAttributes) = stub<Board>

