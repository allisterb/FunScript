namespace FunScript.Bindings.JSXGraph

open System

open FunScript
open FunScript.Bindings

type [<AllowNullLiteral>] PointOptions =
    abstract ``fixed``: bool with get, set
    abstract highlight: bool option with get, set
    abstract snapSizeX: float with get, set
    abstract snapSizeY: float with get, set
    abstract snapToGrid: bool with get, set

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

/// Curves are the common object for function graphs, parametric curves, polar curves, and data plots.
type [<AllowNullLiteral>] Curve =
    inherit GeometryElement
    /// Array holding the x-coordinates of a data plot.
    /// This array can be updated during run time by overwriting the method updateDataArray.
    abstract dataX: ResizeArray<float> with get, set
    /// Array holding the y-coordinates of a data plot.
    /// This array can be updated during run time by overwriting the method updateDataArray.
    abstract dataY: ResizeArray<float> with get, set
    /// Number of points on curves.
    /// This value changes between numberPointsLow and numberPointsHigh.
    /// It is set in updateCurve.
    abstract numberPoints: float with get, set
    /// Stores a quad tree if it is required.
    /// The quad tree is generated in the curve updates and can be used to speed up the hasPoint method.
    abstract qdt: obj option with get, set
    /// For dynamic dataplots updateCurve can be used to compute new entries for the arrays dataX and dataY.
    /// It is used in updateCurve.
    /// Default is an empty method, can be overwritten by the user.
    abstract updateDataArray: (Curve -> unit) with get, set
    /// Add transformations to this curve.
    abstract addTransform: transform: obj -> Curve
    /// Allocate points in the Coords array this.points
    abstract allocatePoints: unit -> unit
    abstract checkReal: unit -> obj option
    abstract generateTerm: varname: obj * xterm: obj * yterm: obj * mi: obj * ma: obj -> obj option
    /// <summary>Checks whether (x,y) is near the curve.</summary>
    /// <param name="x">Coordinate in x direction, screen coordinates.</param>
    /// <param name="y">Coordinate in y direction, screen coordinates.</param>
    /// <param name="start">Optional start index for search on data plots.</param>
    abstract hasPoint: x: float * y: float * ?start: float -> bool
    /// Gives the default value of the right bound for the curve.
    /// May be overwritten in generateTerm.
    abstract maxX: unit -> float
    /// Gives the default value of the left bound for the curve.
    /// May be overwritten in generateTerm.
    abstract minX: unit -> float
    /// Finds dependencies in a given term and notifies the parents by adding the dependent object to the found objects child elements.
    abstract notifyParents: contentStr: string -> unit
    /// Computes for equidistant points on the x-axis the values of the function.
    abstract update: unit -> Curve
    /// Computes for equidistant points on the x-axis the values of the function.
    /// If the mousemove event triggers this update, we use only few points.
    /// Otherwise, e.g. on mouseup, many points are used.
    abstract updateCurve: unit -> Curve
    /// Updates the data points of a parametric curve.
    /// This version is used if doadvancedplot is true.
    abstract updateParametricCurve: mi: float * ma: float -> Curve
    /// Updates the data points of a parametric curve.
    /// This version is used if doadvancedplot is false.
    abstract updateParametricCurveNaive: mi: float * ma: float * len: float -> Curve
    /// Updates the visual contents of the curve.
    abstract updateRenderer: unit -> Curve
    /// Applies the transformations of the curve to the given point p.
    /// Before using it, updateTransformMatrix has to be called.
    abstract updateTransform: p: Point -> Point
    /// The parametric function which defines the x-coordinate of the curve.
    abstract X: t: float * suspendUpdate: bool -> float
    /// The parametric function which defines the y-coordinate of the curve.
    abstract Y: t: float * suspendUpdate: bool -> float
    /// Treat the curve as a curve with homogeneous coordinates.
    abstract Z: t: float -> float

/// Curves are the common object for function graphs, parametric curves, polar curves, and data plots.
//type [<AllowNullLiteral>] CurveStatic =
    /// <param name="board" />
    /// <param name="attributes" />
    /// <param name="type" />
    /// <param name="oclass" />
    //[<EmitConstructor>] abstract Create: board: Board * attributes: GeometryElementAttributes * ``type``: float * oclass: float -> Curve

[<StringEnum; RequireQualifiedAccess; LowerCaseFirst>]
type CurveAttributesCurveType = 
| None
| Plot
| Parameter
| FunctionGraph
| Polar
| Implicit

type [<AllowNullLiteral>] CurveAttributes =
    inherit GeometryElementAttributes
    abstract curveType: CurveAttributesCurveType option with get, set

type [<AllowNullLiteral>] CurveOptions =
    inherit GeometryElementAttributes
    abstract curveType: CurveAttributesCurveType option with get, set
    abstract doAdvancedPlot: bool option with get, set
    abstract doAdvancedPlotOld: bool option with get, set
    abstract handDrawing: bool option with get, set
    abstract label: LabelOptions option with get, set
    abstract numberPointsHigh: float option with get, set
    abstract numberPointsLow: float option with get, set
    abstract plotVersion: float option with get, set
    abstract RDPsmoothing: bool option with get, set
    abstract recursionDepthHigh: float option with get, set
    abstract recursionDepthLow: float option with get, set
    abstract useQDT: bool option with get, set

type [<AllowNullLiteral>] ArrowSpecification =
    abstract ``type``: float option with get, set
    abstract highlightSize: float option with get, set
    abstract size: float option with get, set

type [<StringEnum>] [<RequireQualifiedAccess>] ArcAttributesSelection =
    | Auto
    | Major
    | Minor

type [<AllowNullLiteral>] ArcAttributes =
    inherit CurveAttributes
    abstract anglePoint: PointAttributes option with get, set
    abstract center: PointAttributes option with get, set
    abstract firstArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)> option with get, set
    abstract hasInnerPoints: bool option with get, set
    abstract label: LabelOptions option with get, set
    abstract lastArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)> option with get, set
    abstract radiuspoint: PointAttributes option with get, set
    abstract selection: ArcAttributesSelection option with get, set
    abstract useDirection: bool option with get, set

type [<AllowNullLiteral>] Arc =
    inherit Curve
    /// The point defining the arc's angle.
    abstract anglepoint: Point with get, set
    /// Center of the arc.
    abstract center: Point with get, set
    /// Point defining the arc's radius.
    abstract radiuspoint: Point with get, set
    /// Checks whether (x,y) is within the sector defined by the arc.
    /// x: Coordinate in x direction, screen coordinates.
    /// y: Coordinate in y direction, screen coordinates.
    abstract hasPointSector: x: float * y: float -> bool
    /// Determines the arc's current radius.
    /// i.e. the distance between center and radiuspoint.
    abstract Radius: unit -> float
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ArcAttributes -> Arc
    /// Returns the length of the arc.
    abstract Value: unit -> float


type [<AllowNullLiteral>] ArcOptions =
    inherit CurveOptions
    abstract anglePoint: PointAttributes option with get, set
    abstract center: PointAttributes option with get, set
    abstract firstArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)> option with get, set
    abstract hasInnerPoints: bool option with get, set
    abstract label: LabelOptions option with get, set
    abstract lastArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)> option with get, set
    abstract radiuspoint: PointAttributes option with get, set
    abstract selection: ArcAttributesSelection option with get, set
    abstract useDirection: bool option with get, set

type [<AllowNullLiteral>] Circle =
    inherit GeometryElement
    abstract center: Point with get, set
    abstract midpoint: Point with get, set
    /// <summary>Checks whether (x,y) is near the segment.</summary>
    /// <param name="x">Coordinate in x direction, screen coordinates.</param>
    /// <param name="y">Coordinate in y direction, screen coordinates.</param>
    /// <param name="start">Optional start index for search on data plots.</param>
    abstract hasPoint: x: float * y: float * ?start: float -> bool
    abstract Radius: unit -> float

type [<AllowNullLiteral>] CircleAttributes =
    inherit GeometryElementAttributes
    abstract center: Point option with get, set
    abstract hasInnerPoints: bool option with get, set
    abstract label: LabelOptions option with get, set
    abstract point: Point option with get, set

type [<AllowNullLiteral>] CircleOptions =
    abstract center: PointAttributes option with get, set
    abstract fillColor: string option with get, set
    abstract ``fixed``: bool option with get, set
    abstract hasInnerPoints: bool option with get, set
    abstract highlight: bool option with get, set
    abstract highlightFillColor: string option with get, set
    abstract highlightStrokeColor: string option with get, set
    abstract label: LabelOptions option with get, set
    abstract strokeColor: string option with get, set

type [<AllowNullLiteral>] Circumcircle =
    inherit Circle

type [<AllowNullLiteral>] CircumcircleAttributes =
    inherit CircleAttributes

type [<AllowNullLiteral>] CircumcircleOptions =
    inherit CircleOptions
    abstract useDirection: bool option with get, set

type [<AllowNullLiteral>] CircumcircleArc =
    inherit Arc

type [<AllowNullLiteral>] CircumcircleArcAttributes =
    inherit ArcAttributes

type [<AllowNullLiteral>] CircumcircleArcOptions =
    inherit ArcOptions

(*
type [<AllowNullLiteral>] CircumcircleSector =
    inherit Sector

type [<AllowNullLiteral>] CircumcircleSectorAttributes =
    inherit SectorAttributes

type [<AllowNullLiteral>] CircumcircleSectorOptions =
    inherit SectorOptions
    abstract useDirection: bool option with get, set
    abstract point: PointOptions option with get, set
*)

/// Curves are the common object for function graphs, parametric curves, polar curves, and data plots.
type [<StringEnum>] [<RequireQualifiedAccess>] BoxplotAttributesDir =
    | Horizontal
    | Vertical

type [<AllowNullLiteral>] BoxplotAttributes =
    inherit CurveAttributes
    /// Direction of the box plot.
    abstract dir: BoxplotAttributesDir option with get, set
    /// Relative width of the maximum and minimum quantile.
    abstract smallWidth: float option with get, set

type [<AllowNullLiteral>] Boxplot =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: BoxplotAttributes -> Boxplot

type [<AllowNullLiteral>] GridAttributes =
    inherit CurveAttributes

/// A grid is a set of vertical and horizontal lines to support the user with element placement.
type [<AllowNullLiteral>] Grid =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: GridAttributes -> Grid

type [<AllowNullLiteral>] ImageAttributes =
    inherit CoordsElementAttributes

type [<AllowNullLiteral>] GridOptions =
    inherit CurveOptions
    abstract hasGrid: bool option with get, set
    abstract gridX: float option with get, set
    abstract gridY: float option with get, set
    abstract gridColor: string option with get, set
    abstract gridOpacity: float option with get, set
    abstract gridDash: obj option with get, set
    [<Obsolete("")>]
    abstract snapSizeX: float option with get, set
    [<Obsolete("")>]
    abstract snapSizeY: float option with get, set

type [<AllowNullLiteral>] AxisAttributes =
    inherit GeometryElementAttributes
    /// Attributes for the axis label.
    abstract label: LabelOptions option with get, set
    abstract lastArrow: U2<bool, ArrowSpecification> option with get, set
    abstract margin: float option with get, set
    /// Attributes for the first point on the axis.
    abstract point1: PointAttributes option with get, set
    /// Attributes for the second point on the axis.
    abstract point2: PointAttributes option with get, set
    abstract straightFirst: bool option with get, set
    abstract straightLast: bool option with get, set
    /// Attributes for ticks of the axis.
    abstract ticks: TicksOptions option with get, set
    /// Show / hide ticks.
    [<Obsolete("Use \"ticks: {visible: false}\"")>]
    abstract withTicks: bool option with get, set

type [<AllowNullLiteral>] DefaultAxes =
    abstract x: AxisAttributes with get, set
    abstract y: AxisAttributes with get, set

type [<AllowNullLiteral>] Image =
    inherit CoordsElement
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ImageAttributes -> Image
    
type [<AllowNullLiteral>] TextOptions =
    abstract anchor: U3<Point, Text, Image> option with get, set
    abstract anchorX: AnchorX option with get, set
    abstract anchorY: AnchorY option with get, set
    abstract attractors: ResizeArray<GeometryElement> option with get, set
    abstract cssClass: string option with get, set
    abstract cssDefaultStyle: string option with get, set
    abstract cssStyle: string option with get, set
    abstract digits: float option with get, set
    abstract display: TextOptionsDisplay option with get, set
    abstract dragArea: TextOptionsDragArea option with get, set
    abstract fontSize: float option with get, set
    abstract fontUnit: TextOptionsFontUnit option with get, set
    abstract highlight: bool option with get, set
    abstract highlightCssClass: string option with get, set
    abstract highlightCssDefaultStyle: string option with get, set
    abstract highlightCssStyle: string option with get, set
    abstract highlightStrokeColor: string option with get, set
    abstract highlightStrokeOpacity: float option with get, set
    abstract isLabel: bool option with get, set
    abstract parse: bool option with get, set
    abstract rotate: float option with get, set
    abstract snapSizeX: float option with get, set
    abstract snapSizeY: float option with get, set
    abstract strokeColor: string option with get, set
    abstract useASCIIMathML: bool option with get, set
    abstract useCaja: bool option with get, set
    abstract useMathJax: bool option with get, set
    abstract useKatex: bool option with get, set
    abstract visible: bool option with get, set
    abstract withLabel: bool option with get, set




/// In this class all group management is done.
//type [<AllowNullLiteral>] GroupStatic =
    /// <summary>Creates a new instance of Group.</summary>
    /// <param name="board" />
    /// <param name="id">Unique identifier for this object. If null or an empty string is given, an unique id will be generated by Board.</param>
    /// <param name="name">Not necessarily unique name, displayed on the board. If null or an empty string is given, an unique name will be generated.</param>
    /// <param name="objects">Array of points to add to this group.</param>
    /// <param name="attributes">Defines the visual appearance of the group.</param>
    //[<EmitConstructor>] abstract Create: board: Board * id: string * name: string * objects: ResizeArray<Point> * attributes: GroupAttributes -> Group






type [<AllowNullLiteral>] ImageOptions =
    inherit CoordsElementAttributes
    abstract attractors: ResizeArray<GeometryElementAttributes> option with get, set
    abstract cssClass: string option with get, set
    abstract highlightCssClass: string option with get, set
    abstract imageString: string option with get, set
    abstract rotate: float option with get, set
    abstract snapSizeX: float option with get, set
    abstract snapSizeY: float option with get, set

type [<AllowNullLiteral>] Incircle =
    inherit Circle

type [<AllowNullLiteral>] IncircleAttributes =
    inherit CircleAttributes

type [<AllowNullLiteral>] IncircleOptions =
    inherit CircleOptions

type [<AllowNullLiteral>] Inequality =
    inherit Curve

type [<AllowNullLiteral>] InequalityAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] InequalityOptions =
    inherit CurveOptions
    abstract inverse: bool option with get, set

type [<AllowNullLiteral>] InfoboxOptions =
    inherit TextOptions
    abstract layer: float option with get, set
    abstract needsRegularUpdate: bool option with get, set
    abstract transitionDuration: float option with get, set

type [<AllowNullLiteral>] Text =
    inherit CoordsElement
    abstract getSize: unit -> ( float * float)
    abstract setText: text: string -> Text
    abstract setTextJessieCode: text: string -> unit

type [<StringEnum>] [<RequireQualifiedAccess>] TextAttributesDisplay =
    | Html
    | Internal

type [<AllowNullLiteral>] TextAttributes =
    inherit GeometryElementAttributes
    /// Anchor element of the text.
    /// If it exists, the coordinates of the text are relative to this anchor element.
    abstract anchor: GeometryElement option with get, set
    /// The horizontal alignment of the text.
    /// The default value is 'left'.
    abstract anchorX: AnchorX option with get, set
    /// The vertical alignment of the text.
    /// The default value is 'middle'.
    abstract anchorY: AnchorY option with get, set
    /// List of attractor elements.
    /// If the distance of the text is less than attractorDistance the text is made to glider of this element.
    abstract attractors: ResizeArray<GeometryElement> option with get, set
    /// ???
    abstract color: string option with get, set
    /// The precision of the slider value displayed in the optional text.
    abstract cssClass: string option with get, set
    abstract cssDefaultStyle: string option with get, set
    abstract cssStyle: string option with get, set
    /// Used to round texts given by a number.
    /// The default value is 2.
    abstract digits: float option with get, set
    /// Determines the rendering method of the text.
    abstract display: TextAttributesDisplay option with get, set
    /// Sensitive area for dragging the text.
    /// Possible values are 'all', or something else.
    /// This may be extended to left, right, ... in the future.
    abstract dragArea: U2<string, string> option with get, set
    /// The font size in pixels.
    /// The default value is 12.
    abstract fontSize: float option with get, set
    abstract highlightCssClass: string option with get, set
    abstract highlightCssDefaultStyle: string option with get, set
    abstract highlightCssStyle: string option with get, set
    /// ???
    abstract isLabel: bool option with get, set
    abstract parse: bool option with get, set
    abstract rotate: float option with get, set
    abstract snapSizeX: float option with get, set
    abstract snapSizeY: float option with get, set
    abstract useASCIIMathML: bool option with get, set
    abstract useCaja: bool option with get, set
    abstract useMathJax: bool option with get, set

type [<AllowNullLiteral>] Label =
    inherit Text



type [<AllowNullLiteral>] Legend =
    inherit GeometryElement

type [<AllowNullLiteral>] LegendAttributes =
    inherit GeometryElementAttributes

type [<AllowNullLiteral>] LegendOptions =
    inherit GeometryElementAttributes
    abstract colors: ResizeArray<string> with get, set
    abstract labels: ResizeArray<string> with get, set
    abstract rowHeight: float option with get, set
    /// ???
    abstract style: BoxplotAttributesDir with get, set

type [<AllowNullLiteral>] Locus =
    inherit Curve

type [<AllowNullLiteral>] LocusAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] LocusOptions =
    inherit CurveOptions
    abstract stretch: bool option with get, set
    abstract toOrigin: obj option with get, set
    abstract to10: obj option with get, set
    abstract translateToOrigin: bool option with get, set
    abstract translateTo10: bool option with get, set

type [<AllowNullLiteral>] Mirrorelement =
    inherit GeometryElement



type [<AllowNullLiteral>] MirrorelementAttributes =
    inherit GeometryElementAttributes
    abstract point: PointAttributes option with get, set
    abstract center: PointAttributes option with get, set
    /// Type, used for transformations
    abstract ``type``: string option with get, set

type [<AllowNullLiteral>] MirrorelementOptions =
    inherit GeometryElementOptions
    abstract point: PointOptions option with get, set
    abstract center: PointOptions option with get, set
    /// Type, used for transformations
    abstract ``type``: string option with get, set

type [<AllowNullLiteral>] Normal =
    inherit Line
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: NormalAttributes -> Normal

and [<AllowNullLiteral>] NormalAttributes =
    inherit LineAttributes
    abstract point: PointAttributes option with get, set

type [<AllowNullLiteral>] NormalOptions =
    inherit LineOptions
    abstract point: PointOptions option with get, set

type [<AllowNullLiteral>] Orthogonalprojection =
    inherit Point

type [<AllowNullLiteral>] OrthogonalprojectionAttributes =
    inherit PointAttributes

type [<AllowNullLiteral>] OrthogonalprojectionOptions =
    inherit PointOptions

type [<AllowNullLiteral>] Parallel =
    inherit Line

type [<AllowNullLiteral>] ParallelAttributes =
    inherit LineAttributes
    abstract point: PointAttributes option with get, set

type [<AllowNullLiteral>] ParallelOptions =
    inherit LineOptions
    abstract point: PointOptions option with get, set

/// This element is used to provide a constructor for a generic conic section uniquely defined by five points.
type [<AllowNullLiteral>] Conic =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ConicAttributes -> Conic

and [<AllowNullLiteral>] ConicAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] ConicOptions =
    inherit CurveOptions
    abstract foci: PointOptions option with get, set
    abstract center: PointOptions option with get, set
    abstract point: PointOptions option with get, set
    abstract line: LineAttributes option with get, set

type [<AllowNullLiteral>] Ellipse =
    inherit Conic
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: EllipseAttributes -> Ellipse

and [<AllowNullLiteral>] EllipseAttributes =
    inherit ConicAttributes

type [<AllowNullLiteral>] Hyperbola =
    inherit Conic
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: HyperbolaAttributes -> Hyperbola

and [<AllowNullLiteral>] HyperbolaAttributes =
    inherit ConicAttributes

type [<AllowNullLiteral>] Parabola =
    inherit Conic
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ParabolaAttributes -> Parabola

and [<AllowNullLiteral>] ParabolaAttributes =
    inherit ConicAttributes

type [<StringEnum>] [<RequireQualifiedAccess>] SectorSelection =
    | Minor
    | Major
    | Auto

type [<AllowNullLiteral>] Sector =
    inherit Curve
    abstract anglePoint: Point with get, set
    abstract arc: Arc with get, set
    abstract center: Point with get, set
    /// The label subelement (if it is defined).
    abstract label: Label with get, set
    abstract radiusPoint: Point with get, set
    abstract selection: SectorSelection with get, set
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: SectorAttributes -> Sector

and [<AllowNullLiteral>] SectorAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] SectorOptions =
    inherit CurveOptions
    abstract anglePoint: PointOptions option with get, set
    abstract arc: ArcOptions option with get, set
    abstract center: PointOptions option with get, set
    abstract highlightOnSector: bool option with get, set
    abstract radiuspoint: PointOptions option with get, set
    abstract selection: string option with get, set

/// The angle element is used to denote an angle defined by three points.
/// Visually it is just a Sector element with a radius not defined by the parent elements but by an attribute radius.
/// As opposed to the sector, an angle has two angle points and no radius point.
/// Sector is displayed if type=="sector".
/// If type=="square", instead of a sector a parallelogram is displayed.
/// In case of type=="auto", a square is displayed if the angle is near orthogonal.
/// If no name is provided the angle label is automatically set to a lower greek letter.
type [<AllowNullLiteral>] Angle =
    inherit Sector
    /// Indicates a right angle.
    /// Invisible by default, use dot.visible: true to show.
    /// Though this dot indicates a right angle, it can be visible even if the angle is not a right one.
    abstract dot: Point with get, set
    /// The point defining the radius of the angle element.
    abstract point: Point with get, set
    /// Helper point for angles of type 'square'.
    abstract pointsquare: Point with get, set
    /// Frees an angle from a prescribed value.
    abstract free: unit -> unit
    /// <summary>
    /// Set an angle to a prescribed value given in radians.
    /// This is only possible if the third point of the angle, i.e. the anglepoint is a free point.
    /// </summary>
    /// <param name="val">Number or Function which returns the size of the angle in Radians.</param>
    abstract setAngle: ``val``: U2<float, NumberFunction> -> Angle
    /// Sets an arbitrary number of attributes.
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: AngleAttributes -> Angle
    /// Returns the value of the angle in Radians.
    abstract Value: unit -> float

and [<AllowNullLiteral>] AngleAttributes =
    inherit SectorAttributes
    abstract arc: ArcAttributes option with get, set
    abstract dot: PointAttributes option with get, set
    abstract label: LabelOptions option with get, set
    /// Sensitivity (in degrees) to declare an angle as right angle.
    /// If the angle measure is inside this distance from a right angle, the orthoType of the angle is used for display.
    /// Default Value: 1.0
    abstract orthoSensitivity: float option with get, set
    /// Display type of the angle field in case of a right angle.
    /// Default Value: 'square'
    abstract orthoType: AngleAttributesOrthoType option with get, set
    [<Obsolete("")>]
    abstract pointsquare: PointAttributes option with get, set
    /// Radius of the sector, displaying the angle.
    /// Default Value: 1.0
    abstract radius: float option with get, set
    abstract radiuspoint: PointAttributes option with get, set
    /// Display type of the angle field.
    /// Default Value: 'sector'
    abstract ``type``: AngleAttributesOrthoType option with get, set

and [<StringEnum>] [<RequireQualifiedAccess>] AngleAttributesOrthoType =
    | Sector
    | Sectordot
    | Square
    | None

and [<StringEnum>] [<RequireQualifiedAccess>] AngleOptionsOrthoType =
    | Square
    | Sectordot

type [<AllowNullLiteral>] AngleOptions =
    inherit SectorOptions
    abstract arc: ArcOptions option with get, set
    abstract dot: PointOptions option with get, set
    abstract label: LabelOptions option with get, set
    /// Sensitivity (in degrees) to declare an angle as right angle.
    abstract orthoSensitivity: float option with get, set
    /// Display type of the angle field in case of a right angle.
    abstract orthoType: AngleOptionsOrthoType option with get, set
    [<Obsolete("")>]
    abstract pointsquare: PointOptions option with get, set
    /// Radius of the sector, displaying the angle.
    abstract radius: float option with get, set
    abstract radiuspoint: PointOptions option with get, set
    /// Display type of the angle field.
    abstract ``type``: string option with get, set

type [<AllowNullLiteral>] Functiongraph =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: FunctiongraphAttributes -> Functiongraph

and [<AllowNullLiteral>] FunctiongraphAttributes =
    inherit GeometryElementAttributes
    abstract label: LabelOptions option with get, set










type [<AllowNullLiteral>] Segment =
    inherit Line
    /// <summary>Checks whether (x,y) is near the segment.</summary>
    /// <param name="x">Coordinate in x direction, screen coordinates.</param>
    /// <param name="y">Coordinate in y direction, screen coordinates.</param>
    /// <param name="start">Optional start index for search on data plots.</param>
    abstract hasPoint: x: float * y: float * ?start: float -> bool
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: SegmentAttributes -> Segment

and [<AllowNullLiteral>] SegmentAttributes =
    inherit LineAttributes

type [<AllowNullLiteral>] SegmentOptions =
    inherit LineOptions
type [<AllowNullLiteral>] Perpendicular =
    inherit Segment
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: PerpendicularAttributes -> Perpendicular

and [<AllowNullLiteral>] PerpendicularAttributes =
    inherit SegmentAttributes

type [<AllowNullLiteral>] PerpendicularOptions =
    inherit SegmentOptions

type [<AllowNullLiteral>] PerpendicularSegment =
    inherit Segment

type [<AllowNullLiteral>] PerpendicularSegmentAttributes =
    inherit SegmentAttributes
    abstract point: PointAttributes option with get, set

type [<AllowNullLiteral>] PerpendicularSegmentOptions =
    inherit SegmentOptions
    abstract point: PointOptions option with get, set



type [<AllowNullLiteral>] PrescribedAngleOptions =
    inherit AngleOptions

/// A glider is a point which lives on another geometric element like a line, circle, curve, turtle.
type [<AllowNullLiteral>] Glider =
    inherit Point
    /// When used as a glider this member stores the object, where to glide on.
    /// To set the object to glide on use the method makeGlider.
    /// DO NOT set this property directly as it will break the dependency tree.
    abstract slideObject: GeometryElement with get, set
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: GliderAttributes -> Glider

and [<AllowNullLiteral>] GliderAttributes =
    inherit PointAttributes

type [<AllowNullLiteral>] GliderOptions =
    inherit PointOptions

type [<AllowNullLiteral>] Ticks =
    inherit GeometryElement
    /// <summary>Equidistant ticks. Distance is defined by <c>ticksFunction</c>.</summary>
    abstract equidistant: bool with get, set
    /// Array of fixed ticks.
    abstract fixedTicks: ResizeArray<float> option with get, set
    /// To ensure the uniqueness of label ids this counter is used.
    abstract labelCounter: float with get, set
    /// Array where the labels are saved.
    abstract labels: ResizeArray<Label> with get, set
    /// The line the ticks belong to.
    abstract line: Line with get, set
    /// Least distance between two ticks, measured in pixels.
    abstract minTicksDistance: float with get, set
    /// Stores the ticks coordinates as an array of length 3.
    /// 
    /// The first two entries of the array are path coordinates in screen
    /// coordinates of the tick (arrays of length 2). The 3rd entry is true if
    /// the tick is a major tick, otherwise false.
    /// 
    /// If the tick is outside of the canvas, the return array is empty.
    abstract ticks: obj[] with get, set
/// Hatch marks can be used to mark congruent lines.
type [<AllowNullLiteral>] Hatch =
    inherit Ticks
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: HatchAttributes -> Hatch

and [<AllowNullLiteral>] HatchAttributes =
    inherit TicksAttributes

type [<AllowNullLiteral>] Input =
    inherit Text
    abstract Value: unit -> string
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: InputAttributes -> Input

and [<AllowNullLiteral>] InputAttributes =
    inherit TextAttributes

type [<AllowNullLiteral>] InputOptions =
    inherit TextOptions
    abstract disabled: bool option with get, set
    abstract maxlength: float option with get, set

type [<AllowNullLiteral>] Integral =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: IntegralAttributes -> Integral

and [<AllowNullLiteral>] IntegralAttributes =
    inherit CurveAttributes
    abstract baseLeft: PointAttributes option with get, set
    abstract baseRight: PointAttributes option with get, set
    abstract curveLeft: CurveAttributes option with get, set
    abstract curveRight: CurveAttributes option with get, set

and [<AllowNullLiteral>] IntegralOptions =
    inherit CurveOptions
    abstract axis: IntegralOptionsAxis option with get, set
    abstract baseLeft: PointOptions option with get, set
    abstract baseRight: PointOptions option with get, set
    abstract curveLeft: CurveOptions option with get, set
    abstract curveRight: CurveOptions option with get, set

and [<StringEnum>] [<RequireQualifiedAccess>] IntegralOptionsAxis =
    | X
    | Y
/// A slider can be used to choose values from a given range of numbers.
type [<AllowNullLiteral>] Slider =
    inherit Glider
    /// End value of the slider range.
    abstract _smax: float
    /// Start value of the slider range.
    abstract _smin: float
    /// Returns the current slider value.
    abstract Value: unit -> float
    /// <summary>Sets the attributes of the slider.</summary>
    /// <param name="attributes">The slider attributes.</param>
    /// <returns>The instance of the slider, allowing method chaining.</returns>
    abstract setAttribute: attributes: SliderAttributes -> Slider
    /// <summary>Sets the maximum value of the slider.</summary>
    /// <param name="max">The maximum value.</param>
    /// <returns>The instance of the slider, allowing method chaining.</returns>
    abstract setMax: max: float -> Slider
    
    abstract setMin: min: float -> Slider
    /// <summary>
    /// Sets the value of the slider.
    /// This call must be followed by a board update call.
    /// </summary>
    /// <param name="value">The new value for the slider.</param>
    /// <returns>The instance of the slider, allowing method chaining.</returns>
    abstract setValue: value: float -> Slider

and [<AllowNullLiteral>] SliderAttributes =
    inherit GeometryElementAttributes
    /// Attributes for the base line of the slider.
    abstract baseline: LineAttributes option with get, set
    /// The number of digits of the slider value displayed in the optional text.
    /// The default value is 2.
    abstract digits: float option with get, set
    /// Attributes for the highlighting line of the slider.
    abstract highline: LineAttributes option with get, set
    /// Attributes for the slider label.
    abstract label: LabelOptions option with get, set
    abstract firstArrow: U2<bool, ArrowSpecification> option with get, set
    abstract lastArrow: U2<bool, ArrowSpecification> option with get, set
    /// If true, 'up' events on the baseline will trigger slider moves.
    abstract moveOnUp: bool option with get, set
    /// Attributes for first (left) helper point defining the slider position.
    abstract point1: PointAttributes option with get, set
    /// Attributes for second (right) helper point defining the slider position.
    abstract point2: PointAttributes option with get, set
    /// If not null, this is appended to the value and to unitLabel in the slider label.
    /// Possible types: string, number or function.
    abstract postLabel: U4<string, StringFunction, float, NumberFunction> option with get, set
    abstract showInfobox: bool option with get, set
    /// Size of slider point.
    /// Default Value: 2
    abstract size: float option with get, set
    /// The slider only returns integer multiples of this value, e.g. for discrete values set this property to 1.
    /// For continuous results set this to -1.
    abstract snapWidth: float option with get, set
    /// If not null, this replaces the part "name = " in the slider label.
    /// Possible types: string, number or function.
    abstract suffixLabel: U4<string, StringFunction, float, NumberFunction> option with get, set
    /// Attributes for the ticks of the base line of the slider.
    abstract ticks: TicksAttributes option with get, set
    /// If not null, this is appended to the value in the slider label.
    /// Possible types: string, number or function.
    abstract unitLabel: U4<string, StringFunction, float, NumberFunction> option with get, set
    /// Show slider label.
    abstract withLabel: bool option with get, set
    /// Show slider ticks.
    abstract withTicks: bool option with get, set

type [<AllowNullLiteral>] SliderOptions =
    inherit GeometryElementAttributes
    abstract anchorX: AnchorX option with get, set
    abstract anchorY: AnchorY option with get, set
    abstract baseline: LineOptions option with get, set
    abstract highline: LineOptions option with get, set
    abstract display: string option with get, set
    abstract firstArrow: U2<bool, ArrowSpecification> option with get, set
    abstract lastArrow: U2<bool, ArrowSpecification> option with get, set
    abstract label: LabelOptions option with get, set
    abstract moveOnUp: bool option with get, set
    abstract digits: float option with get, set
    abstract point1: PointOptions option with get, set
    abstract point2: PointOptions option with get, set
    abstract postLabel: U4<string, StringFunction, float, NumberFunction> option with get, set
    abstract showInfobox: bool option with get, set
    abstract size: float option with get, set
    abstract snapWidth: float option with get, set
    abstract step: float option with get, set
    abstract suffixLabel: U4<string, StringFunction, float, NumberFunction> option with get, set
    abstract ticks: TicksOptions option with get, set
    abstract unitLabel: U4<string, StringFunction, float, NumberFunction> option with get, set
    abstract widthOut: float option with get, set
    abstract widthRange: float option with get, set
    abstract withTicks: bool option with get, set

type [<AllowNullLiteral>] Slopetriangle =
    inherit Line
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: SlopetriangleAttributes -> Slopetriangle

and [<AllowNullLiteral>] SlopetriangleAttributes =
    inherit LineAttributes
    abstract baseline: LineAttributes option with get, set
    abstract basepoint: PointAttributes option with get, set
    abstract borders: LineAttributes option with get, set
    abstract glider: GliderAttributes option with get, set
    /// Attributes for the line label.
    abstract label: obj option with get, set
    abstract tangent: LineAttributes option with get, set
    abstract toppoint: PointAttributes option with get, set

type [<AllowNullLiteral>] SlopetriangleOptions =
    inherit LineOptions
    abstract baseline: LineOptions option with get, set
    abstract basepoint: PointOptions option with get, set
    abstract borders: LineOptions option with get, set
    abstract glider: GliderOptions option with get, set
    abstract tangent: LineOptions option with get, set
    abstract topPoint: PointOptions option with get, set

type [<AllowNullLiteral>] Stepfunction =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: StepfunctionAttributes -> Stepfunction

and [<AllowNullLiteral>] StepfunctionAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] StepfunctionOptions =
    inherit CurveOptions

/// With the element tangent the slope of a line, circle, or curve in a certain point can be visualized.
/// A tangent is always constructed by a glider on a line, circle, or curve and describes the tangent in the glider point on that line, circle, or curve.
type [<AllowNullLiteral>] Tangent =
    inherit Line
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: TangentAttributes -> Tangent

and [<AllowNullLiteral>] TangentAttributes =
    inherit LineAttributes




type [<AllowNullLiteral>] Arrow =
    inherit Line
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ArrowAttributes -> Arrow

and [<AllowNullLiteral>] ArrowAttributes =
    inherit GeometryElementAttributes
    abstract firstArrow: U2<bool, ArrowSpecification> option with get, set
    abstract lastArrow: U2<bool, ArrowSpecification> option with get, set

type [<AllowNullLiteral>] ArrowOptions =
    inherit GeometryElementOptions

type [<AllowNullLiteral>] Axis =
    inherit Line
    abstract defaultTicks: Ticks with get, set
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: AxisAttributes -> Axis



type [<AllowNullLiteral>] Bisector =
    inherit Line

type [<AllowNullLiteral>] BisectorAttributes =
    inherit LineAttributes
    abstract point: PointAttributes option with get, set

type [<AllowNullLiteral>] Intersection =
    inherit Point
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: IntersectionAttributes -> Intersection

and [<AllowNullLiteral>] IntersectionAttributes =
    inherit PointAttributes

type [<AllowNullLiteral>] IntersectionOptions =
    inherit PointOptions

type [<AllowNullLiteral>] Metapostspline =
    inherit Curve

type [<AllowNullLiteral>] MetapostsplineAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] Midpoint =
    inherit Point
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: MidpointAttributes -> Midpoint

and [<AllowNullLiteral>] MidpointAttributes =
    inherit PointAttributes

type [<AllowNullLiteral>] MinorArc =
    inherit Arc
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: MinorArcAttributes -> MinorArc

and [<AllowNullLiteral>] MinorArcAttributes =
    inherit ArcAttributes

/// A mirror element is determined by the reflection of a given point across another given point.
type [<AllowNullLiteral>] Mirroelement =
    inherit GeometryElement

/// A reflected point is given by a point and a line.
/// It is determined by the reflection of the given point against the given line.
type [<AllowNullLiteral>] Reflection =
    inherit Point
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ReflectionAttributes -> Reflection

and [<AllowNullLiteral>] ReflectionAttributes =
    inherit PointAttributes

type [<AllowNullLiteral>] ReflectionOptions =
    inherit PointOptions

type [<AllowNullLiteral>] RegularPolygon =
    inherit Polygon

type [<AllowNullLiteral>] RegularPolygonAttributes =
    inherit PolygonAttributes

type [<AllowNullLiteral>] RegularPolygonOptions =
    inherit PolygonOptions

type [<AllowNullLiteral>] Riemannsum =
    inherit Curve
    abstract Value: unit -> float
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: RiemannsumAttributes -> Riemannsum

and [<AllowNullLiteral>] RiemannsumAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] RiemannsumOptions =
    inherit CurveOptions

type [<AllowNullLiteral>] Semicircle =
    inherit Arc

type [<AllowNullLiteral>] SemicircleAttributes =
    inherit ArcAttributes

type [<AllowNullLiteral>] SemicircleOptions =
    inherit ArcOptions



type [<AllowNullLiteral>] IExportsElements =
    [<EmitIndexer>] abstract Item: elementType: string -> obj with get, set

type [<StringEnum>] [<RequireQualifiedAccess>] IExportsNormalizePointFace =
    | X
    | O
    | [<CompiledName("[]")>] LEFT_SQUARE_BRACKET_RIGHT_SQUARE_BRACKET
    | [<CompiledName("+")>] PLUS
    | [<CompiledName("<>")>] LeftRight
    | [<CompiledName("^")>] Up
    | V
    | [<CompiledName("<")>] Left
    | [<CompiledName(">")>] Right

type [<StringEnum>] [<RequireQualifiedAccess>] IExportsRgb2cb =
    | Protanopia
    | Deuteranopia
    | Tritanopia

type [<AllowNullLiteral>] IExportsPalette =
    abstract black: string with get, set
    abstract orange: string with get, set
    abstract skyblue: string with get, set
    abstract bluishgreen: string with get, set
    abstract yellow: string with get, set
    abstract darkblue: string with get, set
    abstract vermillion: string with get, set
    abstract reddishpurple: string with get, set
    abstract blue: string with get, set
    abstract red: string with get, set
    abstract green: string with get, set
    abstract purple: string with get, set
    abstract white: string with get, set

type [<StringEnum>] [<RequireQualifiedAccess>] CoordsCopy =
    | ScrCoords
    | UsrCoords







type [<StringEnum>] [<RequireQualifiedAccess>] ChartAttributesChartStyle =
    | Bar
    | Pie
    | Line

type [<AllowNullLiteral>] Button =
    inherit Text
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ButtonAttributes -> Button

and [<AllowNullLiteral>] ButtonAttributes =
    inherit TextAttributes
    /// Control the attribute "disabled" of the HTML button.
    /// Default Value: false.
    abstract disabled: bool option with get, set

type [<AllowNullLiteral>] Cardinalspline =
    inherit Curve

type [<AllowNullLiteral>] CardinalsplineAttributes =
    inherit CurveAttributes
    abstract createPoints: bool option with get, set
    abstract isArrayOfCoordinates: bool option with get, set
    abstract points: PointAttributes option with get, set

type [<AllowNullLiteral>] CardinalsplineOptions =
    inherit CurveOptions
    abstract createPoints: bool option with get, set
    abstract isArrayOfCoordinates: bool option with get, set
    abstract points: PointOptions option with get, set

type [<AllowNullLiteral>] Chart =
    inherit GeometryElement

type [<AllowNullLiteral>] ChartStatic =
    /// <param name="board" />
    /// <param name="attributes" />
    /// <param name="type" />
    /// <param name="oclass" />
    abstract Create: board: Board * attributes: GeometryElementAttributes * ``type``: float * oclass: float -> Chart

type [<AllowNullLiteral>] ChartAttributes =
    inherit GeometryElementAttributes
    abstract center: PointSpecification option with get, set
    abstract chartStyle: ChartAttributesChartStyle with get, set
    abstract colors: ResizeArray<string> option with get, set
    abstract fillcolor: string option with get, set
    /// Gradient type.
    abstract gradient: string option with get, set
    abstract highlightcolors: ResizeArray<string> option with get, set
    abstract highlightonsector: bool option with get, set
    abstract highlightbysize: bool option with get, set
    abstract label: LabelOptions option with get, set
    abstract labels: ResizeArray<string> option with get, set
    abstract withLines: bool option with get, set

type [<AllowNullLiteral>] Checkbox =
    inherit Text
    abstract rendNodeCheckbox: HTMLInputElement with get, set
    abstract Value: unit -> bool

type [<AllowNullLiteral>] CheckboxAttributes =
    inherit TextAttributes
    abstract ``checked``: bool option with get, set



type [<AllowNullLiteral>] CircumcircleSector =
    inherit Sector

type [<AllowNullLiteral>] CircumcircleSectorAttributes =
    inherit SectorAttributes

type [<AllowNullLiteral>] CircumcircleSectorOptions =
    inherit SectorOptions
    abstract useDirection: bool option with get, set
    abstract point: PointOptions option with get, set

type [<AllowNullLiteral>] Comb =
    inherit Curve

type [<AllowNullLiteral>] CombAttributes =
    inherit CurveAttributes
    abstract angle: float option with get, set
    abstract curve: CurveAttributes option with get, set
    abstract point1: PointAttributes option with get, set
    abstract point2: PointAttributes option with get, set
    abstract frequency: float option with get, set
    abstract reverse: bool option with get, set
    abstract width: float option with get, set

type [<AllowNullLiteral>] CombOptions =
    inherit CurveOptions
    abstract angle: float option with get, set
    abstract curve: CurveOptions option with get, set
    abstract point1: PointOptions option with get, set
    abstract point2: PointOptions option with get, set
    abstract frequency: float option with get, set
    abstract reverse: bool option with get, set
    abstract width: float option with get, set
    /// Control the attribute "disabled" of the HTML checkbox.
    /// Default value is false.
    abstract disabled: bool option with get, set

type [<AllowNullLiteral>] LayerOptions =
    abstract numlayers: float option with get, set
    abstract text: float option with get, set
    abstract point: float option with get, set
    abstract glider: float option with get, set
    abstract arc: float option with get, set
    abstract line: float option with get, set
    abstract circle: float option with get, set
    abstract curve: float option with get, set
    abstract turtle: float option with get, set
    abstract polygon: float option with get, set
    abstract sector: float option with get, set
    abstract angle: float option with get, set
    abstract integral: float option with get, set
    abstract axis: float option with get, set
    abstract ticks: float option with get, set
    abstract grid: float option with get, set
    abstract image: float option with get, set
    abstract trace: float option with get, set
    abstract unused0: float option with get, set
    abstract unused1: float option with get, set
    abstract unused2: float option with get, set
    abstract unused3: float option with get, set
    abstract unused4: float option with get, set
    abstract unused5: float option with get, set
    abstract unused6: float option with get, set
    abstract unused7: float option with get, set
    abstract unused8: float option with get, set
    abstract unused9: float option with get, set

type [<AllowNullLiteral>] NavbarOptions =
    /// Default is '#333333'.
    abstract strokeColor: string option with get, set
    /// Default is 'transparent'.
    abstract fillColor: string option with get, set
    /// Default is '#aaaaaa'.
    abstract highlightFillColor: string option with get, set
    /// Default is '2px'.
    abstract padding: string option with get, set
    /// Default is 'absolute'.
    abstract position: string option with get, set
    /// Default is '14px'.
    abstract fontSize: string option with get, set
    /// Default is 'pointer'.
    abstract cursor: string option with get, set
    /// Default is '100'.
    abstract zIndex: string option with get, set
    /// Default is '5px'.
    abstract right: string option with get, set
    /// Default is '5px'.
    abstract bottom: string option with get, set


type [<AllowNullLiteral>] TapemeasureAttributes =
    inherit LineAttributes
    abstract label: LabelOptions option with get, set
    abstract point1: PointAttributes option with get, set
    abstract point2: PointAttributes option with get, set
    abstract digits: float option with get, set
    abstract ticks: TicksAttributes option with get, set
    abstract withLabel: bool option with get, set
    abstract withTicks: bool option with get, set

type [<AllowNullLiteral>] TapemeasureOptions =
    inherit LineOptions
    abstract digits: float option with get, set

type [<AllowNullLiteral>] Tracecurve =
    inherit Curve

type [<AllowNullLiteral>] TracecurveAttributes =
    inherit CurveAttributes
    abstract numberPoints: float option with get, set

type [<AllowNullLiteral>] TracecurveOptions =
    inherit CurveOptions
    abstract numberPoints: float option with get, set

type [<StringEnum>] [<RequireQualifiedAccess>] TransformationType =
    | Generic
    | Reflect
    | Rotate
    | Scale
    | Shear
    | Translate

type [<AllowNullLiteral>] TurtleOptions =
    inherit GeometryElementOptions
    abstract arrow: ArrowOptions option with get, set

type [<AllowNullLiteral>] JXGOptions =
    abstract angle: AngleOptions with get, set
    abstract arc: ArcAttributes with get, set
    abstract arrow: ArrowAttributes with get, set
    abstract axis: AxisAttributes with get, set
    abstract bisector: BisectorAttributes with get, set
    abstract bisectorlines: {| line1: BisectorAttributes option; line2: BisectorAttributes option |} with get, set
    abstract board: obj with get, set
    abstract button: ButtonAttributes with get, set
    abstract cardinalspline: CardinalsplineAttributes with get, set
    abstract chart: ChartAttributes with get, set
    abstract checkbox: CheckboxAttributes with get, set
    abstract circle: CircleOptions with get, set
    abstract circumcircle: CircumcircleOptions with get, set
    abstract circumcirclearc: CircumcircleArcOptions with get, set
    abstract circumcirclesector: CircumcircleSectorOptions with get, set
    abstract comb: CombOptions with get, set
    abstract conic: ConicOptions with get, set
    abstract curve: CurveOptions with get, set
    abstract elements: GeometryElementAttributes with get, set
    abstract glider: GliderOptions with get, set
    abstract grid: GridOptions with get, set
    abstract group: GroupOptions with get, set
    abstract jc: {| enabled: bool option; compile: bool option |} with get, set
    abstract hatch: HatchAttributes with get, set
    abstract htmlslider: SliderOptions with get, set
    abstract image: ImageOptions with get, set
    abstract incircle: IncircleOptions with get, set
    abstract inequality: InequalityOptions with get, set
    abstract infobox: InfoboxOptions with get, set
    abstract integral: IntegralOptions with get, set
    abstract input: InputOptions with get, set
    abstract intersection: IntersectionOptions with get, set
    abstract label: LabelOptions with get, set
    /// Default ordering of the layers.
    abstract layer: LayerOptions with get, set
    abstract legend: LegendOptions with get, set
    abstract line: LineOptions with get, set
    abstract locus: LocusOptions with get, set
    abstract metapostspline: CardinalsplineOptions with get, set
    abstract mirrorelement: MirrorelementOptions with get, set
    /// Options that are used by the navigation bar.
    abstract navbar: NavbarOptions with get, set
    abstract normal: NormalOptions with get, set
    abstract orthogonalprojection: OrthogonalprojectionOptions with get, set
    abstract ``parallel``: ParallelOptions with get, set
    abstract perpendicular: PerpendicularOptions with get, set
    abstract perpendicularsegment: PerpendicularSegmentOptions with get, set
    abstract point: PointOptions with get, set
    abstract polygon: PolygonOptions with get, set
    abstract polygonalchain: PolygonalChainOptions with get, set
    /// Precision options.
    abstract precision: PrecisionOptions with get, set
    abstract prescribedangle: PrescribedAngleOptions with get, set
    abstract reflection: ReflectionOptions with get, set
    abstract regularpolygon: RegularPolygonOptions with get, set
    abstract riemannsum: RiemannsumOptions with get, set
    abstract sector: SectorOptions with get, set
    abstract segment: SegmentOptions with get, set
    abstract semicircle: SemicircleOptions with get, set
    abstract slider: SliderOptions with get, set
    /// Abbreviations of properties.
    abstract shortcuts: JXGSettingsShortcuts with get, set
    abstract slopetriangle: SlopetriangleOptions with get, set
    abstract stepfunction: StepfunctionOptions with get, set
    abstract takeSizeFromFile: bool option with get, set
    abstract tapemeasure: TapemeasureOptions with get, set
    abstract ticks: TicksOptions with get, set
    abstract text: TextOptions with get, set
    abstract tracecurve: TracecurveOptions with get, set
    abstract turtle: TurtleOptions with get, set

type [<AllowNullLiteral>] JXGSettings =
    abstract grid: GridOptions with get, set
    /// Default ordering of the layers.
    abstract layer: LayerOptions with get, set
    /// Options that are used by the navigation bar.
    abstract navbar: NavbarOptions with get, set
    abstract point: PointAttributes with get, set
    /// Precision options.
    abstract precision: PrecisionOptions with get, set
    /// Abbreviations of properties.
    abstract shortcuts: JXGSettingsShortcuts with get, set
    abstract text: TextOptions with get, set