namespace FunScript.Bindings.JSXGraph

open FunScript
open FunScript.Bindings

[<JS;AutoOpen>]
module Globals =
    type Board with
        [<Emit("JXG.JSXGraph.create({0}, {1}, {2})")>]
        member __.create(element:string, dim:int array, attributes:obj) = stub<Point>

        [<Emit("JXG.JSXGraph.create('point', {0}, {1})")>]
        member __.createPoint(dim:float array, attributes:obj) = stub<Point>

        [<Emit("JXG.JSXGraph.create('polygon', {0}, {1})")>]
        member __.createPolygon(children: GeometryElement array, attributes:obj) = stub<Polygon>


[<JS;RequireQualifiedAccess>]
module JXG =
    type JSXGraph() =
        [<Emit("JXG.JSXGraph.initBoard({0}, {1})")>]
        static member initBoard(box:string, attr:obj) = stub<Board>

        