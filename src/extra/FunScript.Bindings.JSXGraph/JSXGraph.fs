namespace FunScript.Bindings.JSXGraph

open FunScript
open FunScript.Bindings

[<JS;AutoOpen>]
module Globals =
    type Board with
        member __.create(element:string, dim:int array, attributes:obj) = stub<Point>

        [<Emit("{0}.create('point', {1}, {2})")>]
        member __.createPoint(dim:float array, attributes:obj) = stub<Point>
        
        [<Emit("{0}.create('line', {1}, {2})")>]
        member __.createLine(children: Point array, attributes:obj) = stub<Line>

        [<Emit("{0}.create('line', {1}, {2})")>]
        member __.createLine(children: float array, attributes:obj) = stub<Line>
        
        [<Emit("{0}.create('polygon', {1}, {2})")>]
        member __.createPolygon(children: Point array, attributes:obj) = stub<Polygon>

        [<Emit("{0}.create('polygon', {1}, {2})")>]
        member __.createPolygon(children: float array array, attributes:obj) = stub<Polygon>

        [<Emit("{0}.create('polygon', {1}, {2})")>]
        member __.createCircle(children: obj array, attributes:obj) = stub<Circle>


    let newobj<'a> (x:'a->unit ) =
        let o = createEmpty<'a>()
        x(o)
        o

[<JS;RequireQualifiedAccess>]
module JXG =
    type JSXGraph() =
        [<Emit("JXG.JSXGraph.initBoard({0}, {1})")>]
        static member initBoard(box:string, attr:obj) = stub<Board>
    
    [<Emit("JXG.toFixed({0}, {1})")>]
    let toFixed (f:float, n:int) = stub<string>

    [<Emit("JXG.hsv2rgb({0}, {1}, {2})")>]
    let hsv2rgb (h:float, s:float, v:float) = stub<string>

    [<Emit("JXG.deepCopy({0}, {1})")>]
    let deepCopy<'a> (h:'a, s:obj) = stub<obj>

        