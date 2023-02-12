namespace FunScript.Bindings.JSXGraph

open FunScript
open FunScript.Bindings

type [<AllowNullLiteral>] Polygon =
    inherit GeometryElement
    /// References to the points defining the polygon. The last vertex is the same as the first vertex.
    abstract vertices: ResizeArray<Point> with get, set
    abstract addPoints: p: Point -> Polygon
    abstract Area: unit -> float
    /// Bounding box of a polygon.
    /// The bounding box is an array of four numbers:
    /// the first two numbers determine the upper left corner,
    /// the last two number determine the lower right corner of the bounding box.
    abstract boundingBox: unit -> float array
    abstract findPoint: p: Point -> float
    abstract getTextAnchor: unit -> obj
    abstract hasPoint: x: float * y: float -> bool
    /// Hides the element. It will still exist but not be visible on the board.
    /// Alias for JXG.GeometryElement#hide
    abstract hideElement: ?borderless: bool -> unit
    abstract insertPoints: idx: float * p: Point -> Polygon
    abstract intersect: polygon: Polygon -> ResizeArray<ResizeArray<float>>
    abstract Perimeter: unit -> float
    abstract remove: unit -> unit
    abstract removePoints: p: Point -> Polygon
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: PolygonAttributes -> Polygon
    /// <summary>Moves an element by the difference of two coordinates.</summary>
    /// <param name="method">The type of coordinates used here. Possible values are JXG.COORDS_BY_USER and JXG.COORDS_BY_SCREEN.</param>
    /// <param name="coords">coordinates in screen/user units</param>
    /// <param name="oldcoords" />
    /// <returns>Reference to this Polygon.</returns>
    abstract setPositionDirectly: method: float * coords: ResizeArray<obj> * ?oldcoords: ResizeArray<obj> -> Polygon
    /// Make the element visible.
    /// Alias for JXG.GeometryElement#show
    abstract showElement: ?borderless: bool -> unit
    abstract updateRenderer: unit -> unit


and [<AllowNullLiteral>] PolygonAttributes =
    inherit GeometryElementAttributes
    /// Attributes for the polygon border lines.
    abstract borders: LineAttributes option with get, set
    /// If true, moving the mouse over inner points triggers hasPoint.
    abstract hasInnerPoints: bool option with get, set
    /// Attributes for the polygon label.
    abstract label: LabelOptions option with get, set
    /// Attributes for the polygon vertices.
    abstract vertices: PointAttributes option with get, set
    /// Is the polygon bordered by lines?
    abstract withLines: bool option with get, set

and [<AllowNullLiteral>] PolygonOptions =
    inherit GeometryElementAttributes
    /// Attributes for the polygon border lines.
    abstract borders: LineOptions with get, set
    /// If true, moving the mouse over inner points triggers hasPoint.
    abstract hasInnerPoints: bool option with get, set
    /// Attributes for the polygon label.
    abstract label: LabelOptions option with get, set
    /// Attributes for the polygon vertices.
    abstract vertices: PointAttributes option with get, set
    /// Is the polygon bordered by lines?
    abstract withLines: bool option with get, set

and [<AllowNullLiteral>] LineAttributes =
    inherit GeometryElementAttributes
    /// Determines whether the line has an arrow at the first defining point.
    /// 
    /// type=7 is the default for curves if firstArrow: true
    /// 
    /// Default Value: false
    abstract firstArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType option; highlightSize: float option; size: float option |}> option with get, set
    /// Attributes for the line label.
    abstract label: LabelOptions option with get, set
    /// Determines whether the line has an arrow at the second defining point.
    /// 
    /// type=7 is the default for curves if lastArrow: true
    /// 
    /// Default Value: false
    abstract lastArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType option; highlightSize: float option; size: float option |}> option with get, set
    /// Line endings (linecap) of a straight line.
    /// 
    /// Not available for VML renderer.
    /// 
    /// Default Value: 'butt'
    abstract lineCap: LineAttributesLineCap option with get, set
    /// Attributes for first defining point of the line.
    abstract point1: PointAttributes option with get, set
    /// Attributes for second defining point of the line.
    abstract point2: PointAttributes option with get, set
    /// Defines together with Point#snapSizeY the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default x axes of the board.
    /// 
    /// Default Value: 1
    abstract snapSizeX: float option with get, set
    /// Defines together with Point#snapSizeX the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default y axes of the board.
    /// 
    /// Default Value: 1
    abstract snapSizeY: float option with get, set
    /// If set to true, the point will snap to a grid defined by Point#snapSizeX and Point#snapSizeY.
    /// 
    /// Default Value: false
    abstract snapToGrid: bool option with get, set
    /// Determines whether the line is drawn beyond the first defining point.
    /// 
    /// If true, line stretches infinitely in direction of its first point. Otherwise it ends at point1.
    /// 
    /// Default Value: true
    abstract straightFirst: bool option with get, set
    /// Determines whether the line is drawn beyond the second defining point.
    /// 
    /// If true, line stretches infinitely in direction of its second point. Otherwise it ends at point2.
    /// 
    /// Default Value: true
    abstract straightLast: bool option with get, set
    /// Attributes for ticks of the line.
    abstract ticks: TicksOptions option with get, set
    /// If set to true and Line#firstArrow is set to true, the arrow head will just touch the circle line of the start point of the line.
    /// 
    /// Default Value: false
    abstract touchFirstPoint: bool option with get, set
    /// If set to true and Line#lastArrow is set to true, the arrow head will just touch the circle line of the start point of the line.
    /// 
    /// Default Value: false
    abstract touchLastPoint: bool option with get, set

and [<RequireQualifiedAccess>] LineAttributesFirstArrowType =
    | N1 = 1
    | N2 = 2
    | N3 = 3
    | N4 = 4
    | N5 = 5
    | N6 = 6
    | N7 = 7

and [<StringEnum>] [<RequireQualifiedAccess>] LineAttributesLineCap =
    | Butt
    | Round
    | Square

and [<AllowNullLiteral>] LineOptions =
    inherit GeometryElementAttributes
    /// Determines whether the line has an arrow at the first defining point.
    abstract firstArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType option; highlightSize: float option; size: float option |}> option with get, set
    /// If true, the element is fixed and can not be dragged around.
    abstract ``fixed``: bool option with get, set
    abstract label: LabelOptions option with get, set
    /// Determines whether the line has an arrow at the second defining point.
    abstract lastArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType option; highlightSize: float option; size: float option |}> option with get, set
    /// Line endings (linecap) of a straight line.
    /// 
    /// Not available for VML renderer.
    /// 
    /// Default Value: 'butt'
    abstract lineCap: LineAttributesLineCap option with get, set
    abstract point1: PointOptions option with get, set
    abstract point2: PointOptions option with get, set
    abstract snapSizeX: float option with get, set
    abstract snapSizeY: float option with get, set
    /// Determines whether the line is drawn beyond the first defining point.
    abstract straightFirst: bool option with get, set
    /// Determines whether the line is drawn beyond the second defining point.
    abstract straightLast: bool option with get, set
    abstract ticks: TicksOptions option with get, set
    abstract touchFirstPoint: bool option with get, set
    abstract touchLastPoint: bool option with get, set
    abstract margin: float option with get, set
    abstract withTicks: bool option with get, set

and [<AllowNullLiteral>] TicksOptions =
    inherit GeometryElementOptions
    abstract anchor: TicksAttributesAnchor option with get, set
    abstract beautifulScientificTickLabels: bool option with get, set
    abstract defaultDistance: float option with get, set
    abstract drawLabels: bool option with get, set
    abstract drawZero: bool option with get, set
    abstract face: TicksAttributesFace option with get, set
    abstract fillColor: string option with get, set
    abstract generateLabelText: (Coords -> Coords -> U2<Number, String> option -> unit) option with get, set
    abstract generateLabelValue: (Coords -> Coords -> string) option with get, set
    abstract highlightFillColor: string option with get, set
    abstract highlightStrokeColor: string option with get, set
    abstract includeBoundaries: U2<bool, float> option with get, set
    abstract insertTicks: bool option with get, set
    abstract label: LabelOptions option with get, set
    abstract labels: ResizeArray<obj option> option with get, set
    abstract majorHeight: float option with get, set
    abstract maxLabelLength: float option with get, set
    abstract minorHeight: float option with get, set
    abstract minorTicks: float option with get, set
    abstract minTicksDistance: float option with get, set
    abstract needsRegularUpdate: bool option with get, set
    abstract digits: float option with get, set
    abstract scale: float option with get, set
    abstract scaleSymbol: string option with get, set
    abstract strokeColor: string option with get, set
    abstract strokeOpacity: float option with get, set
    abstract strokeWidth: float option with get, set
    abstract ticksDistance: float option with get, set
    abstract tickEndings: (float * float) option with get, set
    abstract ticksPerLabel: float option with get, set
    abstract ``type``: TicksOptionsType option with get, set
    abstract useUnicodeMinus: bool option with get, set
    abstract visible: U2<bool, string> option with get, set

and [<AllowNullLiteral>] TicksAttributes =
    inherit GeometryElementAttributes
    abstract anchor: TicksAttributesAnchor option with get, set
    abstract beautifulScientificTickLabels: bool option with get, set
    abstract defaultDistance: float option with get, set
    abstract drawLabels: bool option with get, set
    abstract drawZero: bool option with get, set
    abstract face: TicksAttributesFace option with get, set
    abstract generateLabelText: (Coords -> Coords -> U2<Number, String> option -> string) option with get, set
    abstract generateLabelValue: (Coords -> Coords -> string) option with get, set
    abstract includeBoundaries: bool option with get, set
    abstract insertTicks: bool option with get, set
    abstract label: LabelOptions option with get, set
    abstract labels: ResizeArray<string> option with get, set
    abstract majorHeight: float option with get, set
    abstract maxLabelLength: float option with get, set
    abstract minTicksDistance: float option with get, set
    abstract minorHeight: float option with get, set
    abstract minorTicks: float option with get, set
    abstract digits: float option with get, set
    abstract scale: float option with get, set
    abstract scaleSymbol: string option with get, set
    abstract tickEndings: ResizeArray<float> option with get, set
    abstract ticksDistance: float option with get, set
    abstract ``type``: TicksAttributesType option with get, set
    abstract useUnicodeMinus: bool option with get, set

and [<StringEnum>] [<RequireQualifiedAccess>] TicksAttributesFace =
    | [<CompiledName("|")>] Bar //``|``
    | [<CompiledName("<")>] Lt//``<``
    | [<CompiledName(">")>] Rt //``>``

type [<AllowNullLiteral>] PolygonalChain =
    inherit Polygon

type [<AllowNullLiteral>] PolygonalChainAttributes =
    inherit PolygonAttributes

type [<AllowNullLiteral>] PolygonalChainOptions =
    inherit PolygonOptions

type [<AllowNullLiteral>] Line =
    inherit GeometryElement
    /// Startpoint of the line.
    abstract point1: Point with get, set
    /// Endpoint of the line.
    abstract point2: Point with get, set
    /// Determines the angle between the positive x axis and the line.
    abstract getAngle: unit -> float
    /// The distance between the two points defining the line.
    abstract L: unit -> float
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: LineAttributes -> Line