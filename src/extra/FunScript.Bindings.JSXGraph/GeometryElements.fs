namespace FunScript.Bindings.JSXGraph

open System

open FunScript
open FunScript.Bindings

/// Same as `Emit("$0[$1]{{=$2}}")`
type EmitIndexerAttribute() =
    inherit EmitAttribute("$0[$1]{{=$2}}")

type [<StringEnum>] [<RequireQualifiedAccess>] TicksAttributesAnchor =
    | Left
    | Middle
    | Right

//type [<StringEnum>] [<RequireQualifiedAccess>] TicksAttributesFace =
//    | [<CompiledName("|")>] ``|``
//    | [<CompiledName("<")>] ``<``
//    | [<CompiledName(">")>] ``>``

type [<StringEnum>] [<RequireQualifiedAccess>] TicksAttributesType =
    | Line
    | String

type [<StringEnum>] [<RequireQualifiedAccess>] TicksOptionsType =
    | Line
    | Linear
    | Polar



type [<StringEnum>] [<RequireQualifiedAccess>] AnchorX =
    | Auto
    | Left
    | Middle
    | Right

type [<StringEnum>] [<RequireQualifiedAccess>] AnchorY =
    | Auto
    | Top
    | Middle
    | Bottom

type [<StringEnum>] [<RequireQualifiedAccess>] LabelOptionsPosition =
    | Lft
    | Rt
    | Top
    | Bot
    | Ulft
    | Urt
    | Llft
    | Lrt

type [<AllowNullLiteral>] LabelOptions =
 abstract anchorX: AnchorX  with get, set
 abstract anchorY: AnchorY  with get, set
 abstract autoPosition: bool with get, set
 abstract color: string  with get, set
 abstract display: string  with get, set
 abstract ``fixed``: bool  with get, set
 abstract fontSize: float  with get, set
 abstract highlight: bool  with get, set
 abstract highlightStrokeColor: string  with get, set
 abstract highlightStrokeOpacity: float  with get, set
 abstract layer: float  with get, set
 abstract needsRegularUpdate: bool  with get, set
 /// Label offset from the label anchor. The label anchor is determined by position.
 abstract offset: (float * float)  with get, set
 abstract parse: bool  with get, set
 /// Determines the label anchor.
 abstract position: LabelOptionsPosition  with get, set
 abstract strokeColor: string  with get, set
 abstract strokeOpacity: float  with get, set
 abstract size: int  with get, set
 abstract useMathJax: bool  with get, set
 abstract visible: U2<bool, string>  with get, set

type [<AllowNullLiteral>] AxisTicks =
    abstract anchorX: AnchorX  with get, set
    abstract anchorY: AnchorY  with get, set
    abstract label: LabelOptions  with get, set
    abstract drawZero: bool  with get, set
    abstract visible: string  with get, set


type [<AllowNullLiteral>] PrecisionOptions =
    abstract enabled: bool  with get, set
    abstract epsilon: float  with get, set
    abstract hasPoint: float  with get, set
    abstract mouse: float  with get, set
    abstract pen: float  with get, set
    abstract touch: float  with get, set
    abstract touchMax: float  with get, set


type [<AllowNullLiteral>] BoardHighlightedObjects =
    [<EmitIndexer>] abstract Item: name: string -> obj with get, set

type [<AllowNullLiteral>] BoardObjects =
    [<EmitIndexer>] abstract Item: id: string -> obj with get, set

type [<AllowNullLiteral>] BoardAddEventContext =
    interface end

type [<AllowNullLiteral>] BoardAddEventReturn =
    interface end

type [<AllowNullLiteral>] BoardOnContext =
    interface end

type [<AllowNullLiteral>] BoardOnReturn =
    interface end

type [<StringEnum>] [<RequireQualifiedAccess>] BoardAddHook =
    | Mouseup
    | Mousedown
    | Update

type [<StringEnum>] [<RequireQualifiedAccess>] BoardEmulateColorblindness =
    | Protanopia
    | Deuteranopia
    | Tritanopia

type [<StringEnum>] [<RequireQualifiedAccess>] BoardInitMoveObject =
    | Mouse
    | Pen
    | Touch

type [<StringEnum>] [<RequireQualifiedAccess>] BoardMoveObject =
    | Mouse
    | Touch

type [<StringEnum>] [<RequireQualifiedAccess>] BoardAttributesMinimizeReflow =
    | Svg
    | All
    | None

type [<StringEnum>] [<RequireQualifiedAccess>] BoardAttributesRenderer =
    | Svg
    | Canvas
    | Vml
    | No
    | Auto



type [<AllowNullLiteral>] BoardAttributesScreenshot =
    /// scaling factor (default 1)
    abstract scale: float  with get, set
    /// format of the sceenshot image.
    abstract ``type``: string  with get, set
    /// Unicode symbol which is shown in the navigation bar. Default: '\u2318'
    abstract symbol: string  with get, set
    /// CSS rules to format the div element containing the screen shot image
    abstract css: string  with get, set
    /// CSS rules to format the close button of the div element containing the screen shot image
    abstract cssButton: string  with get, set

type [<StringEnum>] [<RequireQualifiedAccess>] TextOptionsDisplay =
    | Html
    | Internal

type [<StringEnum>] [<RequireQualifiedAccess>] TextOptionsDragArea =
    | All
    | Small

type [<StringEnum>] [<RequireQualifiedAccess>] TextOptionsFontUnit =
    | Px
    | Vw
    | Vh
    | Vmax
    | Vmin
    | Rem

type [<AllowNullLiteral>] JXGSettingsShortcuts =
    interface end

type [<StringEnum>] [<RequireQualifiedAccess>] ClipGreinerHormann =
    | Difference
    | Intersection
    | Union

/// Attributes used in board initialization.
type [<AllowNullLiteral>] BoardAttributes =
    /// Show default axis.
    /// If shown, the horizontal axis can be accessed via JXG.Board.defaultAxes.x, the
    /// vertical axis can be accessed via JXG.Board.defaultAxes.y. Both axes have a sub-element "defaultTicks".
    /// default false
    abstract axis: bool with get, set
    abstract beautifulScientificTickLabels: bool with get, set
    abstract defaultAxes: obj with get, set
    /// Bounding box of the visible area in user coordinates.
    /// It is an array consisting of four values: [x1, y1, x2, y2].
    /// 
    /// The canvas will be spanned from the upper left corner (x1, y1) to the lower right corner (x2, y2).
    /// 
    /// default is [-5, 5, 5, -5].
    abstract boundingbox: float[] with get, set
    /// Bounding box of the visible area in user coordinates.
    /// It is an array consisting of four values: [x1, y1, x2, y2].
    /// 
    /// The canvas will be spanned from the upper left corner (x1, y1) to the lower right corner (x2, y2).
    /// 
    /// default is [-5, 5, 5, -5].
    abstract boundingBox: float[] with get, set
    abstract description: string with get, set
    abstract maxBoundingBox: float[] with get, set
    /// Supply the document object. Defaults to window.document
    /// 
    /// default false (meaning window.document)
    abstract document: U2<bool, Document> with get, set
    abstract drag: {| enabled: bool  |} with get, set
    /// If true the first element of the set JXG.board.objects having hasPoint==true is taken as drag element.
    /// 
    /// default false
    abstract takeFirst: bool with get, set
    /// If true, when read from a file or string - the size of the div can be changed by the construction text.
    /// 
    /// default false
    abstract takeSizeFromFile: bool with get, set
    /// Time (in msec) between two animation steps.
    /// 
    /// default 35
    abstract animationDelay: float with get, set
    /// Allow user interaction by registering mouse and touch events.
    /// 
    /// default true
    abstract registerEvents: bool with get, set
    abstract maxFrameRate: float with get, set
    /// Change redraw strategy in SVG rendering engine.
    /// 
    /// If set to 'svg', before every redrawing of the JSXGraph construction
    /// the SVG sub-tree of the DOM tree is taken out of the DOM.
    /// 
    /// If set to 'all', before every redrawing of the JSXGraph construction the
    /// complete DOM tree is taken out of the DOM.
    /// If set to 'none' the redrawing is done in-place.
    /// 
    /// Using 'svg' or 'all' speeds up the update process considerably. The risk
    /// is that if there is an exception, only a white div or window is left.
    abstract minimizeReflow: BoardAttributesMinimizeReflow with get, set
    /// <summary>
    /// A number that will be added to the absolute position of the board used in mouse coordinate
    /// calculations in <see cref="JXG.Board.getCoordsTopLeftCorner" />.
    /// 
    /// default 0
    /// </summary>
    abstract offsetX: float with get, set
    /// <summary>
    /// A number that will be added to the absolute position of the board used in mouse coordinate
    /// calculations in <see cref="JXG.Board.getCoordsTopLeftCorner" />.
    /// 
    /// default 0
    /// </summary>
    abstract offsetY: float with get, set
    /// Control the possibilities for panning interaction (i.e. moving the origin).
    abstract pan: {| needShift: bool ; needTwoFingers: bool ; enabled: bool  |} with get, set
    abstract grid: bool with get, set
    /// If set true and
    /// hasPoint() is true for both an element and it's label,
    /// the element (and not the label) is taken as drag element.
    /// 
    /// If set false and hasPoint() is true for both an element and it's label,
    /// the label is taken (if it is on a higher layer than the element)
    /// 
    /// default true
    abstract ignoreLabels: bool with get, set
    /// If set to true the bounding box might be changed such that
    /// the ratio of width and height of the hosting HTML div is equal
    /// to the ratio of wifth and height of the bounding box.
    /// 
    /// This is necessary if circles should look like circles and not
    /// like ellipses. It is recommended to set keepAspectRatio = true
    /// for geometric applets. For function plotting keepAspectRatio = false
    /// might be the better choice.
    /// 
    /// default false
    abstract keepAspectRatio: bool with get, set
    /// Alias for keepAspectRatio.
    abstract keepaspectratio: bool with get, set
    /// Maximum number of digits in automatic label generation.
    /// For example, if set to 1 automatic point labels end at "Z".
    /// If set to 2, point labels end at "ZZ".
    /// 
    /// default 1
    abstract maxNameLength: float with get, set
    /// Default rendering engine. Possible values are 'svg', 'canvas', 'vml', 'no', or 'auto'.
    /// If the rendering engine is not available JSXGraph tries to detect a different engine.
    /// 
    /// In case of 'canvas' it is advisable to call 'board.update()' after all elements have been
    /// constructed. This ensures that all elements are drawn with their intended visual appearance.
    /// 
    /// default 'auto'
    abstract renderer: BoardAttributesRenderer with get, set
    /// Control if JSXGraph reacts to resizing of the JSXGraph container element
    /// by the user / browser.
    /// The attribute "throttle" determines the minimal time in msec between to
    /// resize calls.
    abstract resize: {| enabled: bool ; throttle: float |} with get, set
    abstract selection: BoardAttributesSelection with get, set
    /// Show a button which allows to clear all traces of a board.
    /// 
    /// default false
    abstract showClearTraces: bool with get, set
    /// Show copyright string in canvas.
    /// 
    /// default true
    abstract showCopyright: bool with get, set
    /// Show a button in the navigation bar to start fullscreen mode.
    /// 
    /// default false
    abstract showFullscreen: bool with get, set
    abstract fullscreen: {| symbol: string |} with get, set
    /// Determines whether the information box is displayed when hovering the mouse over geometry elements.
    abstract showInfobox: bool with get, set
    /// Show a button in the navigation bar to enable screenshots.
    /// 
    /// default false
    abstract showScreenshot: bool with get, set
    /// Attributes used to control the screenshot function.
    abstract screenshot: BoardAttributesScreenshot with get, set
    /// Display of navigation arrows and zoom buttons
    /// 
    /// default true
    abstract showNavigation: bool with get, set
    /// Show a button to force reload of a construction.
    /// Works only with the JessieCode tag
    /// 
    /// default false
    abstract showReload: bool with get, set
    /// Display of zoom buttons. To show zoom buttons, additionally
    /// showNavigation has to be set to true.
    /// 
    /// default true
    abstract showZoom: bool with get, set
    /// Title string for the board.
    /// Primarily used in an invisible text element which is adressed by
    /// the attribute 'aria-labelledby' from the JSXGraph container.
    /// JSXGraph creates a new div-element with id "{containerid}_ARIAlabel"
    /// containing this string.
    abstract title: string with get, set
    /// Control the possibilities for zoom interaction.
    abstract zoom: U2<bool, ZoomOptions> with get, set
    /// Additional zoom factor multiplied to zoomX and zoomY.
    /// default 1.0
    abstract zoomFactor: float with get, set
    /// Zoom factor in horizontal direction.
    /// default 1.0
    abstract zoomX: float with get, set
    /// Zoom factor in vertical direction.
    /// default 1.0
    abstract zoomY: float with get, set

and [<AllowNullLiteral>] ZoomOptions =
    /// Horizontal zoom factor (multiplied to Board.zoomX).
    abstract factorX: float  with get, set
    /// Vertical zoom factor (multiplied to Board.zoomY).
    abstract factorY: float  with get, set
    /// Allow zooming by mouse wheel or by pinch-to-zoom gesture on touch devices.
    abstract wheel: bool  with get, set
    /// Mouse wheel zooming needs pressing of the Shift key.
    abstract needShift: bool  with get, set
    /// Minimal values of Board.zoomX and Board.zoomY. Limits zoomOut.
    abstract min: float  with get, set
    /// Maximal values of Board.zoomX and Board.zoomY. Limits zoomIn.
    abstract max: float  with get, set
    /// Allow pinch-to-zoom to zoom only horizontal axis.
    abstract pinchHorizontal: bool  with get, set
    /// Allow pinch-to-zoom to zoom only vertical axis.
    abstract pinchVertical: bool  with get, set
    /// Sensitivity (in degrees) for recognizing horizontal or vertical pinch-to-zoom gestures.
    abstract pinchSensitivity: float  with get, set

and [<AllowNullLiteral>] BoardAttributesSelection =
    abstract enabled: bool  with get, set
    abstract fillColor: string  with get, set
    abstract name: string  with get, set
    abstract needShift: bool  with get, set
    abstract needCtrl: bool  with get, set
    abstract vertices: PointAttributes  with get, set
    abstract visible: bool  with get, set
    abstract withLines: bool  with get, set


/// This is the basic class for geometry elements like points, circles and lines.
and [<AllowNullLiteral>] GeometryElement =
    /// Reference to the board associated with the element.
    abstract board: obj
    /// The string used with Board.create.
    abstract elType: string
    /// If element has a label subelement then this property will be set to true.
    /// Default Value: false
    abstract hasLabel: bool
    /// True, if the element is currently highlighted.
    /// Default Value: false
    abstract highlighted: bool
    /// Unique identifier for the element. Equivalent to id-attribute of renderer element.
    abstract id: string with get, set
    /// <summary>The label subelement (if it is defined).</summary>
    /// <seealso cref="hasLabel" />
    abstract label: Text  with get, set
    /// Not necessarily unique name for the element.
    abstract name: string with get, set
    /// Controls if updates are necessary.
    abstract needsUpdate: bool with get, set
    /// Stores all Intersection Objects which in this moment are not real and so hide this element.
    abstract notExistingParents: obj with get, set
    /// Counts the number of objects drawn as part of the trace of the element.
    abstract numTraces: float with get, set
    /// Ids of elements on which this element depends directly are stored here.
    abstract parents: ResizeArray<string> with get, set
    /// Quadratic form representation of circles (and conics)
    abstract quadraticform: ResizeArray<obj> with get, set
    /// Stores the SVG (or VML) rendering node for the element.
    abstract rendNode: HTMLElement with get, set
    /// The homogeneous coordinates of the line ([C,A,B] where A*x+B*y+C*z=0).
    abstract stdform: float * float * float with get, set
    /// Subs contains the subelements, created during the create method.
    abstract subs: obj with get, set
    /// Stores variables for symbolic computations.
    abstract symbolic: obj with get, set
    /// Keeps track of all objects drawn as part of the trace of the element.
    abstract traces: obj with get, set
    /// Stores the transformations which are applied during update in an array
    abstract transformations: ResizeArray<obj> with get, set
    /// Type of the element.
    abstract ``type``: float with get, set
    /// An associative array containing all visual properties.
    abstract visProp: GeometryElementVisProp with get, set
    /// An associative array containing visual properties which are calculated from the attribute values (i.e. visProp) and from other constraints.
    /// An example: if an intersection point does not have real coordinates, visPropCalc.visible is set to false.
    /// Additionally, the user can control visibility with the attribute "visible", even by supplying a functions as value.
    abstract visPropCalc: GeometryElementVisProp with get, set
    /// <summary>Add an element as a child to the current element. Can be used to model dependencies between geometry elements.</summary>
    /// <param name="obj">The dependent object.</param>
    abstract addChild: obj: GeometryElement -> unit
    /// <summary>
    /// Adds ids of elements to the array this.parents.
    /// This method needs to be called if some dependencies can not be detected automatically by JSXGraph.
    /// For example if a function graph is given by a function which referes to coordinates of a point, calling addParents() is necessary.
    /// </summary>
    /// <param name="parents">Array of elements or ids of elements. Alternatively, one can give a list of objects as parameters.</param>
    /// <returns>reference to the object itself.</returns>
    abstract addParents: parents: ResizeArray<obj> -> GeometryElement
    /// <summary>
    /// Rotate texts or images by a given degree.
    /// Works only for texts where JXG.Text#display equal to "internal".
    /// </summary>
    /// <param name="angle">The degree of the rotation (90 means vertical text).</param>
    abstract addRotation: angle: float -> unit
    /// <summary>Get the value of the property key.</summary>
    /// <param name="key">The name of the property you are looking for.</param>
    abstract getAttribute: key: string -> obj 
    /// Returns the element name.
    abstract getName: unit -> string
    /// <summary>
    /// Hide the element. It will still exist but not be visible on the board.
    /// Alias for "element.setAttribute({visible: false});"
    /// </summary>
    /// <returns>Reference to the element</returns>
    abstract hide: unit -> unit
    /// <summary>
    /// Hides the element. It will still exist but not be visible on the board.
    /// Alias for JXG.GeometryElement#hide
    /// </summary>
    /// <returns>Reference to the element</returns>
    abstract hideElement: unit -> unit
    /// <summary>
    /// Unregister an event handler.
    /// For a list of possible events see documentation of the elements and objects implementing the EventEmitter interface.
    /// </summary>
    /// <param name="event" />
    /// <param name="handler" />
    /// <returns>Reference to the object.</returns>
    abstract off: ``event``: string * ?handler: (Event -> unit) -> GeometryElement
    /// <summary>
    /// Register a new event handler.
    /// For a list of possible events see documentation of the elements and objects implementing the EventEmitter interface.
    /// </summary>
    /// <param name="event" />
    /// <param name="handler" />
    /// <param name="context">The context the handler will be called in, default is the element itself.</param>
    /// <returns>Reference to the object.</returns>
    abstract on: ``event``: string * handler: (Event -> unit) * ?context: obj -> GeometryElement
    /// <summary>Sets an arbitrary number of attributes.</summary>
    /// <param name="attributes">An object with attributes.</param>
    abstract setAttribute: attributes: GeometryElementAttributes -> GeometryElement
    abstract setDash: dash: float -> unit
    /// <summary>Show the element or hide it. If hidden, it will still exist but not be visible on the board.</summary>
    /// <param name="value">true: show the element, false: hide the element</param>
    abstract setDisplayRendNode: value: bool -> GeometryElement
    /// Sets a label and its text. If the label doesn't exist, it creates one.
    abstract setLabel: label: string -> unit
    /// <summary>Updates the element's label text, strips all html.</summary>
    /// <param name="text">The element label text.</param>
    abstract setLabelText: text: string -> string
    /// <summary>Updates the element's label text and the element's attribute "name", strips all html.</summary>
    /// <param name="name">The element name.</param>
    abstract setName: name: string -> string
    /// <summary>
    /// Sets ids of elements to the array this.parents.
    /// First, this.parents is cleared.
    /// See JXG.GeometryElement#addParents.
    /// </summary>
    /// <param name="parents">Array of elements or ids of elements. Alternatively, one can give a list of objects as parameters.</param>
    /// <returns>Reference to the element.</returns>
    abstract setParents: parents: ResizeArray<U2<string, GeometryElement>> -> GeometryElement
    /// <summary>
    /// Translates the object by (x, y).
    /// In case the element is defined by points, the defining points are translated,
    /// e.g. a circle constructed by a center point and a point on the circle line.
    /// </summary>
    /// <param name="method">The type of coordinates used here. Possible values are JXG.COORDS_BY_USER and JXG.COORDS_BY_SCREEN.</param>
    /// <param name="coords">coordinates in screen/user units</param>
    /// <returns>Reference to the element.</returns>
    abstract setPosition: method: float * coords: ResizeArray<float> -> GeometryElement
    /// <summary>Moves an element by the difference of two coordinates.</summary>
    /// <param name="method">The type of coordinates used here. Possible values are JXG.COORDS_BY_USER and JXG.COORDS_BY_SCREEN.</param>
    /// <param name="coords">coordinates in screen/user units</param>
    /// <returns>Reference to the element.</returns>
    abstract setPositionDirectly: method: float * coords: ResizeArray<float> -> GeometryElement
    /// <summary>
    /// Make the element visible.
    /// Alias for "element.setAttribute({visible: true});"
    /// </summary>
    /// <returns>Reference to the element</returns>
    abstract show: unit -> unit
    /// <summary>
    /// Make the element visible.
    /// Alias for JXG.GeometryElement#show
    /// </summary>
    /// <returns>Reference to the element</returns>
    abstract showElement: unit -> unit
    /// <summary>
    /// Snaps the element to points.
    /// Only works for points.
    /// Points will snap to the next point as defined in their properties JXG.Point#attractorDistance and JXG.Point#attractorUnit.
    /// Lines and circles will snap their parent points to points.
    /// </summary>
    /// <returns>Reference to the element.</returns>
    abstract snapToPoints: unit -> GeometryElement
    /// <summary>
    /// General update method.
    /// Should be overwritten by the element itself.
    /// Can be used sometimes to commit changes to the object.
    /// </summary>
    /// <returns>Reference to the element.</returns>
    abstract update: unit -> GeometryElement



and [<AllowNullLiteral>] BoardElementsByName =
    [<EmitIndexer>] abstract Item: name: string -> GeometryElement with get, set

and [<AllowNullLiteral>] GeometryElementVisProp =
    [<EmitIndexer>] abstract Item: name: string -> obj with get, set

and [<StringEnum>] [<RequireQualifiedAccess>] GeometryElementAttributesGradient =
    | Linear
    | Radial

and [<AllowNullLiteral>] GeometryElementAttributesTraceAttributes =
    interface end

/// In this class all group management is done.
and [<AllowNullLiteral>] Group =
    inherit GeometryElement
    /// <summary>Adds all points in a group to this group.</summary>
    /// <param name="group">The group added to this group.</param>
    abstract addGroup: group: Group -> Group
    /// <summary>Adds ids of elements to the array this.parents. This is a copy of Element.addParents.</summary>
    /// <param name="parents">Array of elements or ids of elements. Alternatively, one can give a list of objects as parameters.</param>
    abstract addParents: parents: ResizeArray<U2<string, GeometryElement>> -> Group
    /// <summary>Adds an Point to this group.</summary>
    /// <param name="object">The point added to the group.</param>
    abstract addPoint: object: Point -> Group
    /// <summary>Adds multiple points to this group.</summary>
    /// <param name="objects">An array of points to add to the group.</param>
    abstract addPoints: objects: ResizeArray<Point> -> Group
    /// <summary>Adds a point to the set of rotation points of the group. Dragging at one of these points results into a rotation of the whole group around the rotation center of the group {@see JXG.Group#setRotationCenter}.</summary>
    /// <param name="point" />
    abstract addRotationPoint: point: Point -> Group
    /// <summary>Adds a point to the set of the scale points of the group. Dragging at one of these points results into a scaling of the whole group.</summary>
    /// <param name="point" />
    /// <param name="direction">Restricts the directions to be scaled. Possible values are 'x', 'y', 'xy'. Default value is 'xy'.</param>
    abstract addScalePoint: point: Point * ?direction: GroupAddScalePoint -> Group
    /// <summary>Adds a point to the set of the translation points of the group. Dragging one of these points results into a translation of the whole group.</summary>
    /// <param name="point" />
    abstract addTranslationPoint: point: Point -> Group
    /// List of the element ids resp. values used as parents in JXG.Board#create.
    abstract getParents: unit -> ResizeArray<string>
    /// <summary>Removes a point from the group.</summary>
    /// <param name="point" />
    abstract removePoint: point: Point -> Group
    /// <summary>Removes the rotation property from a point of the group.</summary>
    /// <param name="point" />
    abstract removeRotationPoint: point: Point -> Group
    /// <summary>Removes the scaling property from a point of the group.</summary>
    /// <param name="point" />
    abstract removeScalePoint: point: Point -> Group
    /// <summary>Removes the translation property from a point of the group.</summary>
    /// <param name="point" />
    abstract removeTranslationPoint: point: Point -> Group
    /// <summary>Sets ids of elements to the array this.parents. This is a copy of Element.setParents First, this.parents is cleared. See Group#addParents.</summary>
    /// <param name="parents" />
    abstract setParents: parents: ResizeArray<U2<string, GeometryElement>> -> Group
    /// <summary>Sets the center of rotation for the group. This is either a point or the centroid of the group.</summary>
    /// <param name="object" />
    abstract setRotationCenter: object: U4<Point, float * float, (unit -> float * float), string> -> Group
    /// <summary>Sets the rotation points of the group. Dragging at one of these points results into a rotation of the whole group around the rotation center of the group {@see JXG.Group#setRotationCenter}.</summary>
    /// <param name="objects" />
    abstract setRotationPoints: objects: U2<Point, ResizeArray<Point>> -> Group
    /// <summary>Sets the center of scaling for the group. This is either a point or the centroid of the group.</summary>
    /// <param name="object" />
    abstract setScaleCenter: object: U4<Point, float * float, (unit -> float * float), string> -> Group
    /// <summary>Sets the scale points of the group. Dragging at one of these points results into a scaling of the whole group.</summary>
    /// <param name="objects">Array of JXG.Point or arbitrary number of JXG.Point elements.</param>
    /// <param name="direction">Restricts the directions to be scaled. Possible values are 'x', 'y', 'xy'. Default value is 'xy'. By default, all points of the group are translation points.</param>
    abstract setScalePoints: objects: U2<Point, ResizeArray<Point>> * ?direction: GroupAddScalePoint -> Group
    /// <summary>Sets the translation points of the group. Dragging at one of these points results into a translation of the whole group.</summary>
    /// <param name="objects">Array of JXG.Point or arbitrary number of JXG.Point elements. By default, all points of the group are translation points.</param>
    abstract setTranslationPoints: objects: U2<Point, ResizeArray<Point>> -> Group
    /// Releases all elements of this group.
    abstract ungroup: unit -> Group
    /// Sends an update to all group members. This method is called from the points' coords object event listeners and not by the board.
    abstract update: unit -> Group
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: GroupAttributes -> Group

and [<StringEnum>] [<RequireQualifiedAccess>] GroupAddScalePoint =
    | X
    | Y
    | Xy

and [<AllowNullLiteral>] Point =
    inherit CoordsElement
    /// Getter method for x, this is used by for CAS-points to access point coordinates.
    abstract X: unit -> float
    /// Getter method for y, this is used by for CAS-points to access point coordinates.
    abstract Y: unit -> float
    abstract Dist: point: Point -> float
    /// <summary>Test if the point is on (is incident with) the element.</summary>
    /// <param name="element">The geometry element being used as a reference point.</param>
    /// <param name="tolerance">The optional tolerance value. Defaults to Math.eps</param>
    abstract isOn: element: GeometryElement * ?tolerance: float -> bool
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: PointAttributes -> Point
    abstract ref: U2<float * float, (unit -> float * float)> with get, set
    abstract scale: U2<float * float, (unit -> float * float)> with get, set
    abstract dp: U2<float * float, (unit -> float * float)> with get, set

and [<AllowNullLiteral>] PointAttributes =
    inherit CoordsElementAttributes
    /// If the distance of the point to one of its attractors is less than this number the point will be a glider on this attracting element.
    /// If set to zero nothing happens.
    /// Default Value: 0
    abstract attractorDistance: float  with get, set
    /// List of attractor elements.
    /// If the distance of the point is less than attractorDistance the point is made to glider of this element.
    /// Default Value: empty
    abstract attractors: ResizeArray<obj >  with get, set
    /// Unit for attractorDistance and snatchDistance, used for magnetized points and for snapToPoints.
    /// Default Value: 'user'
    abstract attractorUnit: PointAttributesAttractorUnit  with get, set
    /// ???
    abstract color: string  with get, set
    /// There are different point styles which differ in appearance.
    abstract face: FaceType  with get, set
    /// ???
    abstract highlight: obj  with get, set
    /// List of elements which are ignored by snapToPoints.
    abstract ignoredSnapToPoints: ResizeArray<GeometryElement>  with get, set
    /// Truncating rule for the digits in the infobox.
    /// 'auto' - done automatically.
    /// 'none' - no truncation.
    /// number: truncate after the specified number of digits with JXG.toFixed().
    /// Default: 'auto'
    abstract infoboxDigits: U2<float, string>  with get, set
    /// ???
    abstract label: LabelOptions  with get, set
    /// ???
    abstract radius: float  with get, set
    /// If true, the infobox is shown on mouse over, else not.
    /// Default: true.
    abstract showInfobox: bool  with get, set
    /// Size of a point, either in pixel or user coordinates.
    /// Means radius resp. half the width of a point (depending on the face).
    /// Default Value: 3
    abstract size: float  with get, set
    /// Unit for size.
    /// Default Value: 'screen'
    abstract sizeUnit: PointAttributesAttractorUnit  with get, set
    /// <summary>
    /// Defines together with <c>snapSizeY</c> the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default x axes of the board.
    /// Default Value: 1
    /// </summary>
    abstract snapSizeX: float  with get, set
    /// <summary>
    /// Defines together with <c>snapSizeX</c> the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default y axes of the board.
    /// Default Value: 1
    /// </summary>
    abstract snapSizeY: float  with get, set
    /// <summary>
    /// If set to true, the point will snap to a grid defined by <c>snapSizeX</c> and <c>snapSizeY</c>.
    /// Default Value: false
    /// </summary>
    abstract snapToGrid: bool  with get, set
    /// <summary>
    /// If set to true, the point will snap to the nearest point in distance of <c>attractorDistance</c>.
    /// Default Value: false
    /// </summary>
    abstract snapToPoints: bool  with get, set
    /// If the distance of the point to one of its attractors is at least this number the point will be released from being a glider on the attracting element.
    /// Default Value 0
    abstract snatchDistance: float  with get, set
    /// This attribute was used to determined the point layout.
    /// It was derived from GEONExT and was replaced by Point#face and Point#size.
    /// Default Value: 5
    abstract style: float  with get, set
    /// If true, the point size changes on zoom events.
    /// Default Value: false
    abstract zoom: bool  with get, set

and [<AllowNullLiteral>] CoordsElementAttributes =
    inherit GeometryElementAttributes
    abstract slideObject: GeometryElement  with get, set



and [<AllowNullLiteral>] GroupAttributes =
    inherit GeometryElementAttributes
    abstract size: float  with get, set

and [<AllowNullLiteral>] GroupOptions =
    inherit GeometryElementAttributes

and [<StringEnum>] [<RequireQualifiedAccess>] PointAttributesAttractorUnit =
    | Screen
    | User

and [<StringEnum>] [<RequireQualifiedAccess>] FaceType =
    | X
    | Cross
    | O
    | Circle
    | [<CompiledName("[]")>] LEFT_SQUARE_BRACKET_RIGHT_SQUARE_BRACKET
    | Square
    | [<CompiledName("+")>] PLUS
    | Plus
    | [<CompiledName("<>")>] Diamond
    | [<CompiledName("^")>] TriangleUp
    | TriangleDown
    | [<CompiledName("<")>] TriangleLeft
    | [<CompiledName(">")>] TriangleRight

and [<AllowNullLiteral>] GeometryElementOptions =
    inherit GeometryElementAttributes

/// Options for the CoordsElement moveAlong method.
and [<AllowNullLiteral>] MoveAlongOptions =
    /// A function that is called as soon as the animation is finished.
    abstract callback: unit -> unit
    /// If path is an array moveAlong() will interpolate the path using JXG.Math.Numerics.Neville.
    /// Set this flag to false if you don't want to use interpolation.
    abstract interpolate: bool  with get, set

/// Options for the CoordsElement moveTo method.
and [<AllowNullLiteral>] MoveToOptions =
    /// A function that is called as soon as the animation is finished.
    abstract callback: unit -> unit
    /// Animation effects like speed fade in and out.
    /// possible values are '<>' for speed increase on start and slow down at the end (default) and '--' for constant speed during the whole animation.
    abstract effect: MoveToOptionsEffect  with get, set

/// Options for the CoordsElement visit method.
and [<AllowNullLiteral>] VisitOptions =
    /// A function that is called as soon as the animation is finished.
    abstract callback: unit -> unit
    /// Animation effects like speed fade in and out.
    /// possible values are '<>' for speed increase on start and slow down at the end (default) and '--' for constant speed during the whole animation.
    /// Default is '<>'.
    abstract effect: MoveToOptionsEffect  with get, set
    /// How often this animation should be repeated.
    /// Default is 1.
    abstract repeat: float  with get, set

and [<StringEnum>] [<RequireQualifiedAccess>] MoveToOptionsEffect =
    | [<CompiledName("<>")>] Diamond //``<>``
    | [<CompiledName("--")>] Dash //``--``

and [<AllowNullLiteral>] CoordsElement =
    inherit GeometryElement
    /// Coordinates of the element.
    abstract coords: Coords with get, set
    /// Getter method for x, this is used by for CAS-points to access point coordinates.
    abstract X: unit -> float
    /// Getter method for y, this is used by for CAS-points to access point coordinates.
    abstract Y: unit -> float
    /// <param name="path">The path the point is moved on. This can be either an array of arrays or containing x and y values of the points of the path, or an array of points, or a function taking the amount of elapsed time since the animation has started and returns an array containing a x and a y value or NaN. In case of NaN the animation stops.</param>
    /// <param name="time">The time in milliseconds in which to finish the animation</param>
    /// <param name="options">Optional settings for the animation.</param>
    /// <returns>Reference to itself.</returns>
    abstract moveAlong: path: ResizeArray<PointSpecification> * time: float * ?options: MoveAlongOptions -> CoordsElement
    /// <summary>
    /// Starts an animated point movement towards the given coordinates where.
    /// The animation is done after time milliseconds.
    /// If the second parameter is not given or is equal to 0, setPosition() is called, see #setPosition.
    /// </summary>
    /// <param name="where">Array containing the x and y coordinate of the target location.</param>
    /// <param name="time">Number of milliseconds the animation should last.</param>
    /// <param name="options">Optional settings for the animation.</param>
    /// <returns>Reference to itself.</returns>
    abstract moveTo: where: PointSpecification * ?time: float * ?options: MoveToOptions -> CoordsElement
    /// <summary>Animate the point.</summary>
    /// <param name="direction">The direction the glider is animated. Can be +1 or -1.</param>
    /// <param name="stepCount">The number of steps.</param>
    abstract startAnimation: direction: float * stepCount: float -> unit
    /// Stop animation.
    abstract stopAnimation: unit -> unit
    /// <summary>
    /// Starts an animated point movement towards the given coordinates where.
    /// After arriving at where the point moves back to where it started.
    /// The animation is done after time milliseconds.
    /// </summary>
    /// <param name="where">Array containing the x and y coordinate of the target location.</param>
    /// <param name="time">Number of milliseconds the animation should last.</param>
    /// <param name="options">Optional settings for the animation.</param>
    /// <returns>Reference to itself.</returns>
    abstract visit: where: ResizeArray<PointSpecification> * ?time: float * ?options: VisitOptions -> CoordsElement

/// This is the Coordinates class. All members a coordinate has to provide are defined here.
and [<AllowNullLiteral>] Coords =
    /// Stores the board the object is used on.
    abstract board: obj with get, set
    /// If true, this coordinates object will emit update events every time the coordinates are set.
    abstract emitter: bool with get, set
    /// Stores coordinates for screen view as homogeneous coordinates.
    abstract scrCoords: float[] with get, set
    /// Stores coordinates for user view as homogeneous coordinates.
    abstract usrCoords: float[] with get, set
   
    /// <summary>Calculate distance of one point to another.</summary>
    /// <param name="method">The type of coordinates used here. Possible values are JXG.COORDS_BY_USER and JXG.COORDS_BY_SCREEN.</param>
    /// <param name="coordinates">The Coords object to which the distance is calculated.</param>
    /// <returns>The distance.</returns>
    abstract distance: method: CoordType * coordinates: Coords -> float
    /// <summary>Set coordinates by either user coordinates or screen coordinates and recalculate the other one.</summary>
    /// <param name="method">The type of coordinates used here. Possible values are COORDS_BY_USER and COORDS_BY_SCREEN.</param>
    /// <param name="coordinates">An array of affine coordinates the Coords object is set to.</param>
    /// <param name="doRound">flag If true or null round the coordinates in usr2screen. This is used in smooth curve plotting. Internet Explorer needs rounded coordinates. If doRound==false we have to round in updatePathString.</param>
    /// <param name="noevent" />
    /// <returns>A reference to this coords object.</returns>
    abstract setCoordinates: method: CoordType * coordinates: float * float * float * ?doRound: bool * ?noevent: bool -> Coords
    /// <summary>Test if one of the usrCoords is NaN or the coordinates are infinite.</summary>
    /// <returns>true if the coordinates are finite, false otherwise.</returns>
    abstract isReal: unit -> bool

and [<RequireQualifiedAccess>] CoordType =
     | N1 = 1
     | N2 = 2

and CoordSpecification = U2<NumberOrFunction, GEONExT>
    
and PointSpecification = U4<ResizeArray<CoordSpecification>, Point, (unit -> Point), GEONExT>

and GEONExT = string

and [<AllowNullLiteral>] HandlerFunction =
    [<Emit("$0($1...)")>] abstract Invoke: unit -> obj 

and ImageURL =
    string

and [<AllowNullLiteral>] BooleanFunction =
    [<Emit("$0($1...)")>] abstract Invoke: unit -> bool

and [<AllowNullLiteral>] NumberFunction =
    [<Emit("$0($1...)")>] abstract Invoke: unit -> float

and [<AllowNullLiteral>] StringFunction =
    [<Emit("$0($1...)")>] abstract Invoke: unit -> string

and StringOrFunction =
    U2<string, StringFunction>

and NumberOrFunction =
    U2<float, NumberFunction>

and [<AllowNullLiteral>] BoardGroups =
    [<EmitIndexer>] abstract Item: id: string -> Group with get, set

//and Coordinate =
//    U5<float, string, NumberFunction, Point, Transformation>

and [<AllowNullLiteral>] GeometryElementAttributes =
    /// ???
    abstract color: string  with get, set
    /// Determines the elements border-style.
    /// Possible values are:
    /// 0 for a solid line,
    /// 1 for a dotted line,
    /// 2 for a line with small dashes,
    /// 3 for a line with medium dashes,
    /// 4 for a line with big dashes,
    /// 5 for a line with alternating medium and big dashes and large gaps, and
    /// 6 for a line with alternating medium and big dashes and small gaps.
    abstract dash: U2<float, string>  with get, set
    /// If true the element will be drawn in grey scale colors to visualize that it's only a draft.
    abstract draft: U2<bool, GeometryElementAttributes>  with get, set
    /// ???
    abstract dragToTopOfLayer: bool  with get, set
    /// The fill color of this geometry element.
    abstract fillColor: string  with get, set
    /// Opacity for fill color.
    abstract fillOpacity: U2<float, NumberFunction>  with get, set
    /// If true, the element is fixed and can not be dragged around.
    abstract ``fixed``: bool  with get, set
    /// If true the element is fixed and can not be dragged around. The element
    /// will even stay at its position on zoom and moveOrigin events.
    /// Only free elements like points, texts, curves can be frozen.
    abstract frozen: bool  with get, set
    /// Gradient type.
    abstract gradient: GeometryElementAttributesGradient  with get, set
    /// Angle (in radians) of the gradiant in case the gradient is of type 'linear'. If the angle is 0, the first color is on
    /// the left and the second color is on the right. If the angle is pi/4 the first color is on top and the second
    /// color at the bottom.
    /// 
    /// default 0
    abstract gradientAngle: U2<float, NumberFunction>  with get, set
    /// From the SVG specification: ‘cx’, ‘cy’ and ‘r’ define the largest (i.e., outermost) circle for the radial gradient.
    /// The gradient will be drawn such that the 100% gradient stop is mapped to the perimeter of this largest
    /// (i.e., outermost) circle. For radial gradients in canvas this is the value 'x1'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientCX: obj  with get, set
    /// From the SVG specification: ‘cx’, ‘cy’ and ‘r’ define the largest (i.e., outermost) circle for the radial gradient.
    /// The gradient will be drawn such that the 100% gradient stop is mapped to the perimeter of this largest
    /// (i.e., outermost) circle. For radial gradients in canvas this is the value 'y1'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientCY: obj  with get, set
    /// The gradientEndOffset attribute is a number (ranging from 0 to 1) which indicates where the second
    /// gradient stop is placed, see the SVG specification for more information. For linear gradients, this attribute
    /// represents a location along the gradient vector. For radial gradients, it represents a percentage distance
    /// from (fx,fy) to the edge of the outermost/largest circle.
    /// 
    /// default 1.0
    abstract gradientEndOffset: obj  with get, set
    /// This attribute defines the radius of the start circle of the radial gradient. The gradient will be drawn such
    /// that the 0% <stop> is mapped to the perimeter of the start circle. For radial gradients in canvas this is the
    /// value 'r0'. Takes a value between 0 and 1.
    /// 
    /// default 0.0
    abstract gradientFR: obj  with get, set
    /// ‘fx’ and ‘fy’ define the focal point for the radial gradient. The gradient will be drawn such that the 0%
    /// gradient stop is mapped to (fx, fy). For radial gradients in canvas this is the value 'x0'. Takes a value
    /// between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientFX: obj  with get, set
    /// y-coordinate of the circle center for the second color in case of gradient 'radial'. (The attribute fy in SVG)
    /// For radial gradients in canvas this is the value 'y0'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientFY: obj  with get, set
    /// From the SVG specification: ‘cx’, ‘cy’ and ‘r’ define the largest (i.e., outermost) circle for the radial gradient.
    /// The gradient will be drawn such that the 100% gradient stop is mapped to the perimeter of this largest
    /// (i.e., outermost) circle. For radial gradients in canvas this is the value 'r1'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientR: obj  with get, set
    /// Second color for gradient.
    /// 
    /// default '#ffffff'
    abstract gradientSecondColor: obj  with get, set
    /// Opacity of second gradient color. Takes a value between 0 and 1.
    /// 
    /// default 1
    abstract gradientSecondOpacity: obj  with get, set
    /// The gradientStartOffset attribute is a number (ranging from 0 to 1) which indicates where the first
    /// gradient stop is placed, see the SVG specification for more information. For linear gradients, this attribute
    /// represents a location along the gradient vector. For radial gradients, it represents a percentage distance
    /// from (fx,fy) to the edge of the outermost/largest circle.
    /// 
    /// default 0.0
    abstract gradientStartOffset: obj  with get, set
    abstract highlight: bool  with get, set
    /// The fill color of the given geometry element when the mouse is pointed over it.
    abstract highlightFillColor: string  with get, set
    /// Opacity for fill color when the object is highlighted.
    abstract highlightFillOpacity: float  with get, set
    /// The stroke color of the given geometry element when the user moves the mouse over it.
    abstract highlightStrokeColor: string  with get, set
    /// Opacity for stroke color when the object is highlighted.
    abstract highlightStrokeOpacity: float  with get, set
    /// Width of the element's stroke when the mouse is pointed over it.
    abstract highlightStrokeWidth: float  with get, set
    /// <summary>???</summary>
    abstract isLabel: bool  with get, set
    /// ???
    /// Display layer which will contain the element.
    abstract layer: float  with get, set
    /// Precision options for JSXGraph elements.
    /// This attributes takes either the value 'inherit' or an object of the form:
    /// <pre>
    /// precision: {
    ///       touch: 30,
    ///       mouse: 4,
    ///       pen: 4
    /// }
    /// </pre>
    abstract precision: PrecisionOptions  with get, set
    /// ???
    /// Not necessarily unique name for the element.
    abstract name: U2<string, (unit -> string)>  with get, set
    /// If this is set to true, the element is updated in every update
    /// call of the board. If set to false, the element is updated only after
    /// zoom events or more generally, when the bounding box has been changed.
    abstract needsRegularUpdate: bool  with get, set
    /// ???
    abstract opacity: float  with get, set
    /// ???
    /// A private element will be inaccessible in certain environments, e.g. a graphical user interface.
    abstract priv: bool  with get, set
    /// Determines whether two-finger manipulation of this object may change its size.
    /// If set to false, the object is only rotated and translated.
    abstract scalable: bool  with get, set
    /// If true the element will get a shadow.
    abstract shadow: bool  with get, set
    /// Snaps the element or its parents to the grid. Currently only relevant for points, circles,
    /// and lines. Points are snapped to grid directly, on circles and lines it's only the parent
    /// points that are snapped
    abstract snapToGrid: bool  with get, set
    /// The stroke color of the given geometry element.
    abstract strokeColor: U2<string, (unit -> string)>  with get, set
    /// Opacity for element's stroke color.
    abstract strokeOpacity: float  with get, set
    /// Width of the element's stroke.
    abstract strokeWidth: U3<float, NumberFunction, string>  with get, set
    /// ???
    abstract style: U2<float, string>  with get, set
    /// Type, used for transformations
    abstract ``type``: string  with get, set
    /// <summary>
    /// If true the element will be traced, i.e. on every movement the element will be copied
    /// to the background. Use <see cref="JXG.GeometryElement.clearTrace" /> to delete the trace elements.
    /// </summary>
    abstract trace: bool  with get, set
    /// Extra visual properties for traces of an element
    abstract traceAttributes: GeometryElementAttributesTraceAttributes  with get, set
    /// Transition duration (in milliseconds) for color and opacity changes.
    abstract transitionDuration: float  with get, set
    /// If false the element won't be visible on the board, otherwise it is shown.
    abstract visible: U3<bool, BooleanFunction, string>  with get, set
    /// If true, a label will display the element's name.
    abstract withLabel: bool  with get, set
type [<AllowNullLiteral>] PointOptions =
    abstract ``fixed``: bool with get, set
    abstract highlight: bool  with get, set
    abstract snapSizeX: float with get, set
    abstract snapSizeY: float with get, set
    abstract snapToGrid: bool with get, set

type [<AllowNullLiteral>] Polygon =
    inherit GeometryElement
    /// References to the points defining the polygon. The last vertex is the same as the first vertex.
    abstract borders: ResizeArray<Line> with get, set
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
    abstract borders: LineAttributes  with get, set
    /// If true, moving the mouse over inner points triggers hasPoint.
    abstract hasInnerPoints: bool  with get, set
    /// Attributes for the polygon label.
    abstract label: LabelOptions  with get, set
    /// Attributes for the polygon vertices.
    abstract vertices: PointAttributes  with get, set
    /// Is the polygon bordered by lines?
    abstract withLines: bool  with get, set

and [<AllowNullLiteral>] PolygonOptions =
    inherit GeometryElementAttributes
    /// Attributes for the polygon border lines.
    abstract borders: LineOptions with get, set
    /// If true, moving the mouse over inner points triggers hasPoint.
    abstract hasInnerPoints: bool  with get, set
    /// Attributes for the polygon label.
    abstract label: LabelOptions  with get, set
    /// Attributes for the polygon vertices.
    abstract vertices: PointAttributes  with get, set
    /// Is the polygon bordered by lines?
    abstract withLines: bool  with get, set

and [<AllowNullLiteral>] LineAttributes =
    inherit GeometryElementAttributes
    /// Determines whether the line has an arrow at the first defining point.
    /// 
    /// type=7 is the default for curves if firstArrow: true
    /// 
    /// Default Value: false
    abstract firstArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType ; highlightSize: float ; size: float  |}>  with get, set
    /// Attributes for the line label.
    abstract label: LabelOptions  with get, set
    /// Determines whether the line has an arrow at the second defining point.
    /// 
    /// type=7 is the default for curves if lastArrow: true
    /// 
    /// Default Value: false
    abstract lastArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType ; highlightSize: float ; size: float  |}>  with get, set
    /// Line endings (linecap) of a straight line.
    /// 
    /// Not available for VML renderer.
    /// 
    /// Default Value: 'butt'
    abstract lineCap: LineAttributesLineCap  with get, set
    /// Attributes for first defining point of the line.
    abstract point1: PointAttributes  with get, set
    /// Attributes for second defining point of the line.
    abstract point2: PointAttributes  with get, set
    /// Defines together with Point#snapSizeY the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default x axes of the board.
    /// 
    /// Default Value: 1
    abstract snapSizeX: float  with get, set
    /// Defines together with Point#snapSizeX the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default y axes of the board.
    /// 
    /// Default Value: 1
    abstract snapSizeY: float  with get, set
    /// If set to true, the point will snap to a grid defined by Point#snapSizeX and Point#snapSizeY.
    /// 
    /// Default Value: false
    abstract snapToGrid: bool  with get, set
    /// Determines whether the line is drawn beyond the first defining point.
    /// 
    /// If true, line stretches infinitely in direction of its first point. Otherwise it ends at point1.
    /// 
    /// Default Value: true
    abstract straightFirst: bool  with get, set
    /// Determines whether the line is drawn beyond the second defining point.
    /// 
    /// If true, line stretches infinitely in direction of its second point. Otherwise it ends at point2.
    /// 
    /// Default Value: true
    abstract straightLast: bool  with get, set
    /// Attributes for ticks of the line.
    abstract ticks: TicksOptions  with get, set
    /// If set to true and Line#firstArrow is set to true, the arrow head will just touch the circle line of the start point of the line.
    /// 
    /// Default Value: false
    abstract touchFirstPoint: bool  with get, set
    /// If set to true and Line#lastArrow is set to true, the arrow head will just touch the circle line of the start point of the line.
    /// 
    /// Default Value: false
    abstract touchLastPoint: bool  with get, set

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
    abstract firstArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType ; highlightSize: float ; size: float  |}>  with get, set
    /// If true, the element is fixed and can not be dragged around.
    abstract ``fixed``: bool  with get, set
    abstract label: LabelOptions  with get, set
    /// Determines whether the line has an arrow at the second defining point.
    abstract lastArrow: U2<bool, {| ``type``: LineAttributesFirstArrowType ; highlightSize: float ; size: float  |}>  with get, set
    /// Line endings (linecap) of a straight line.
    /// 
    /// Not available for VML renderer.
    /// 
    /// Default Value: 'butt'
    abstract lineCap: LineAttributesLineCap  with get, set
    abstract point1: PointOptions  with get, set
    abstract point2: PointOptions  with get, set
    abstract snapSizeX: float  with get, set
    abstract snapSizeY: float  with get, set
    /// Determines whether the line is drawn beyond the first defining point.
    abstract straightFirst: bool  with get, set
    /// Determines whether the line is drawn beyond the second defining point.
    abstract straightLast: bool  with get, set
    abstract ticks: TicksOptions  with get, set
    abstract touchFirstPoint: bool  with get, set
    abstract touchLastPoint: bool  with get, set
    abstract margin: float  with get, set
    abstract withTicks: bool  with get, set

and [<AllowNullLiteral>] Line =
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

and [<AllowNullLiteral>] TicksOptions =
    inherit GeometryElementOptions
    abstract anchor: TicksAttributesAnchor  with get, set
    abstract beautifulScientificTickLabels: bool  with get, set
    abstract defaultDistance: float  with get, set
    abstract drawLabels: bool  with get, set
    abstract drawZero: bool  with get, set
    abstract face: TicksAttributesFace  with get, set
    abstract fillColor: string  with get, set
    abstract generateLabelText: (Coords -> Coords -> U2<Number, String>  -> unit)  with get, set
    abstract generateLabelValue: (Coords -> Coords -> string)  with get, set
    abstract highlightFillColor: string  with get, set
    abstract highlightStrokeColor: string  with get, set
    abstract includeBoundaries: U2<bool, float>  with get, set
    abstract insertTicks: bool  with get, set
    abstract label: LabelOptions  with get, set
    abstract labels: ResizeArray<obj >  with get, set
    abstract majorHeight: float  with get, set
    abstract maxLabelLength: float  with get, set
    abstract minorHeight: float  with get, set
    abstract minorTicks: float  with get, set
    abstract minTicksDistance: float  with get, set
    abstract needsRegularUpdate: bool  with get, set
    abstract digits: float  with get, set
    abstract scale: float  with get, set
    abstract scaleSymbol: string  with get, set
    abstract strokeColor: string  with get, set
    abstract strokeOpacity: float  with get, set
    abstract strokeWidth: float  with get, set
    abstract ticksDistance: float  with get, set
    abstract tickEndings: (float * float)  with get, set
    abstract ticksPerLabel: float  with get, set
    abstract ``type``: TicksOptionsType  with get, set
    abstract useUnicodeMinus: bool  with get, set
    abstract visible: U2<bool, string>  with get, set

and [<AllowNullLiteral>] TicksAttributes =
    inherit GeometryElementAttributes
    abstract anchor: TicksAttributesAnchor  with get, set
    abstract beautifulScientificTickLabels: bool  with get, set
    abstract defaultDistance: float  with get, set
    abstract drawLabels: bool  with get, set
    abstract drawZero: bool  with get, set
    abstract face: TicksAttributesFace  with get, set
    abstract generateLabelText: (Coords -> Coords -> U2<Number, String>  -> string)  with get, set
    abstract generateLabelValue: (Coords -> Coords -> string)  with get, set
    abstract includeBoundaries: bool  with get, set
    abstract insertTicks: bool  with get, set
    abstract label: LabelOptions  with get, set
    abstract labels: ResizeArray<string>  with get, set
    abstract majorHeight: float  with get, set
    abstract maxLabelLength: float  with get, set
    abstract minTicksDistance: float  with get, set
    abstract minorHeight: float  with get, set
    abstract minorTicks: float  with get, set
    abstract digits: float  with get, set
    abstract scale: float  with get, set
    abstract scaleSymbol: string  with get, set
    abstract tickEndings: ResizeArray<float>  with get, set
    abstract ticksDistance: float  with get, set
    abstract ``type``: TicksAttributesType  with get, set
    abstract useUnicodeMinus: bool  with get, set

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
    abstract qdt: obj  with get, set
    /// For dynamic dataplots updateCurve can be used to compute new entries for the arrays dataX and dataY.
    /// It is used in updateCurve.
    /// Default is an empty method, can be overwritten by the user.
    abstract updateDataArray: (Curve -> unit) with get, set
    /// Add transformations to this curve.
    abstract addTransform: transform: obj -> Curve
    /// Allocate points in the Coords array this.points
    abstract allocatePoints: unit -> unit
    abstract checkReal: unit -> obj 
    abstract generateTerm: varname: obj * xterm: obj * yterm: obj * mi: obj * ma: obj -> obj 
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
    abstract curveType: CurveAttributesCurveType  with get, set

type [<AllowNullLiteral>] CurveOptions =
    inherit GeometryElementAttributes
    abstract curveType: CurveAttributesCurveType  with get, set
    abstract doAdvancedPlot: bool  with get, set
    abstract doAdvancedPlotOld: bool  with get, set
    abstract handDrawing: bool  with get, set
    abstract label: LabelOptions  with get, set
    abstract numberPointsHigh: float  with get, set
    abstract numberPointsLow: float  with get, set
    abstract plotVersion: float  with get, set
    abstract RDPsmoothing: bool  with get, set
    abstract recursionDepthHigh: float  with get, set
    abstract recursionDepthLow: float  with get, set
    abstract useQDT: bool  with get, set

type [<AllowNullLiteral>] ArrowSpecification =
    abstract ``type``: float  with get, set
    abstract highlightSize: float  with get, set
    abstract size: float  with get, set

type [<StringEnum>] [<RequireQualifiedAccess>] ArcAttributesSelection =
    | Auto
    | Major
    | Minor

type [<AllowNullLiteral>] ArcAttributes =
    inherit CurveAttributes
    abstract anglePoint: PointAttributes  with get, set
    abstract center: PointAttributes  with get, set
    abstract firstArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)>  with get, set
    abstract hasInnerPoints: bool  with get, set
    abstract label: LabelOptions  with get, set
    abstract lastArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)>  with get, set
    abstract radiuspoint: PointAttributes  with get, set
    abstract selection: ArcAttributesSelection  with get, set
    abstract useDirection: bool  with get, set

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
    abstract anglePoint: PointAttributes  with get, set
    abstract center: PointAttributes  with get, set
    abstract firstArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)>  with get, set
    abstract hasInnerPoints: bool  with get, set
    abstract label: LabelOptions  with get, set
    abstract lastArrow: U3<ArrowSpecification, bool, (unit -> U2<ArrowSpecification, bool>)>  with get, set
    abstract radiuspoint: PointAttributes  with get, set
    abstract selection: ArcAttributesSelection  with get, set
    abstract useDirection: bool  with get, set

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
    abstract center: Point  with get, set
    abstract hasInnerPoints: bool  with get, set
    abstract label: LabelOptions  with get, set
    abstract point: Point  with get, set

type [<AllowNullLiteral>] CircleOptions =
    abstract center: PointAttributes  with get, set
    abstract fillColor: string  with get, set
    abstract ``fixed``: bool  with get, set
    abstract hasInnerPoints: bool  with get, set
    abstract highlight: bool  with get, set
    abstract highlightFillColor: string  with get, set
    abstract highlightStrokeColor: string  with get, set
    abstract label: LabelOptions  with get, set
    abstract strokeColor: string  with get, set

type [<AllowNullLiteral>] Circumcircle =
    inherit Circle

type [<AllowNullLiteral>] CircumcircleAttributes =
    inherit CircleAttributes

type [<AllowNullLiteral>] CircumcircleOptions =
    inherit CircleOptions
    abstract useDirection: bool  with get, set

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
    abstract useDirection: bool  with get, set
    abstract point: PointOptions  with get, set
*)

/// Curves are the common object for function graphs, parametric curves, polar curves, and data plots.
type [<StringEnum>] [<RequireQualifiedAccess>] BoxplotAttributesDir =
    | Horizontal
    | Vertical

type [<AllowNullLiteral>] BoxplotAttributes =
    inherit CurveAttributes
    /// Direction of the box plot.
    abstract dir: BoxplotAttributesDir  with get, set
    /// Relative width of the maximum and minimum quantile.
    abstract smallWidth: float  with get, set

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
    abstract hasGrid: bool  with get, set
    abstract gridX: float  with get, set
    abstract gridY: float  with get, set
    abstract gridColor: string  with get, set
    abstract gridOpacity: float  with get, set
    abstract gridDash: obj  with get, set
    [<Obsolete("")>]
    abstract snapSizeX: float  with get, set
    [<Obsolete("")>]
    abstract snapSizeY: float  with get, set

type [<AllowNullLiteral>] AxisAttributes =
    inherit GeometryElementAttributes
    /// Attributes for the axis label.
    abstract label: LabelOptions  with get, set
    abstract lastArrow: U2<bool, ArrowSpecification>  with get, set
    abstract margin: float  with get, set
    /// Attributes for the first point on the axis.
    abstract point1: PointAttributes  with get, set
    /// Attributes for the second point on the axis.
    abstract point2: PointAttributes  with get, set
    abstract straightFirst: bool  with get, set
    abstract straightLast: bool  with get, set
    /// Attributes for ticks of the axis.
    abstract ticks: TicksOptions  with get, set
    /// Show / hide ticks.
    [<Obsolete("Use \"ticks: {visible: false}\"")>]
    abstract withTicks: bool  with get, set

type [<AllowNullLiteral>] DefaultAxes =
    abstract x: AxisAttributes with get, set
    abstract y: AxisAttributes with get, set

type [<AllowNullLiteral>] Image =
    inherit CoordsElement
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ImageAttributes -> Image
    
type [<AllowNullLiteral>] TextOptions =
    abstract anchor: U3<Point, Text, Image>  with get, set
    abstract anchorX: AnchorX  with get, set
    abstract anchorY: AnchorY  with get, set
    abstract attractors: ResizeArray<GeometryElement>  with get, set
    abstract cssClass: string  with get, set
    abstract cssDefaultStyle: string  with get, set
    abstract cssStyle: string  with get, set
    abstract digits: float  with get, set
    abstract display: TextOptionsDisplay  with get, set
    abstract dragArea: TextOptionsDragArea  with get, set
    abstract fontSize: float  with get, set
    abstract fontUnit: TextOptionsFontUnit  with get, set
    abstract highlight: bool  with get, set
    abstract highlightCssClass: string  with get, set
    abstract highlightCssDefaultStyle: string  with get, set
    abstract highlightCssStyle: string  with get, set
    abstract highlightStrokeColor: string  with get, set
    abstract highlightStrokeOpacity: float  with get, set
    abstract isLabel: bool  with get, set
    abstract parse: bool  with get, set
    abstract rotate: float  with get, set
    abstract snapSizeX: float  with get, set
    abstract snapSizeY: float  with get, set
    abstract strokeColor: string  with get, set
    abstract useASCIIMathML: bool  with get, set
    abstract useCaja: bool  with get, set
    abstract useMathJax: bool  with get, set
    abstract useKatex: bool  with get, set
    abstract visible: bool  with get, set
    abstract withLabel: bool  with get, set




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
    abstract attractors: ResizeArray<GeometryElementAttributes>  with get, set
    abstract cssClass: string  with get, set
    abstract highlightCssClass: string  with get, set
    abstract imageString: string  with get, set
    abstract rotate: float  with get, set
    abstract snapSizeX: float  with get, set
    abstract snapSizeY: float  with get, set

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
    abstract inverse: bool  with get, set

type [<AllowNullLiteral>] InfoboxOptions =
    inherit TextOptions
    abstract layer: float  with get, set
    abstract needsRegularUpdate: bool  with get, set
    abstract transitionDuration: float  with get, set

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
    abstract anchor: GeometryElement  with get, set
    /// The horizontal alignment of the text.
    /// The default value is 'left'.
    abstract anchorX: AnchorX  with get, set
    /// The vertical alignment of the text.
    /// The default value is 'middle'.
    abstract anchorY: AnchorY  with get, set
    /// List of attractor elements.
    /// If the distance of the text is less than attractorDistance the text is made to glider of this element.
    abstract attractors: ResizeArray<GeometryElement>  with get, set
    /// ???
    abstract color: string  with get, set
    /// The precision of the slider value displayed in the optional text.
    abstract cssClass: string  with get, set
    abstract cssDefaultStyle: string  with get, set
    abstract cssStyle: string  with get, set
    /// Used to round texts given by a number.
    /// The default value is 2.
    abstract digits: float  with get, set
    /// Determines the rendering method of the text.
    abstract display: TextAttributesDisplay  with get, set
    /// Sensitive area for dragging the text.
    /// Possible values are 'all', or something else.
    /// This may be extended to left, right, ... in the future.
    abstract dragArea: U2<string, string>  with get, set
    /// The font size in pixels.
    /// The default value is 12.
    abstract fontSize: float  with get, set
    abstract highlightCssClass: string  with get, set
    abstract highlightCssDefaultStyle: string  with get, set
    abstract highlightCssStyle: string  with get, set
    /// ???
    abstract isLabel: bool  with get, set
    abstract parse: bool  with get, set
    abstract rotate: float  with get, set
    abstract snapSizeX: float  with get, set
    abstract snapSizeY: float  with get, set
    abstract useASCIIMathML: bool  with get, set
    abstract useCaja: bool  with get, set
    abstract useMathJax: bool  with get, set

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
    abstract rowHeight: float  with get, set
    /// ???
    abstract style: BoxplotAttributesDir with get, set

type [<AllowNullLiteral>] Locus =
    inherit Curve

type [<AllowNullLiteral>] LocusAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] LocusOptions =
    inherit CurveOptions
    abstract stretch: bool  with get, set
    abstract toOrigin: obj  with get, set
    abstract to10: obj  with get, set
    abstract translateToOrigin: bool  with get, set
    abstract translateTo10: bool  with get, set

type [<AllowNullLiteral>] Mirrorelement =
    inherit GeometryElement



type [<AllowNullLiteral>] MirrorelementAttributes =
    inherit GeometryElementAttributes
    abstract point: PointAttributes  with get, set
    abstract center: PointAttributes  with get, set
    /// Type, used for transformations
    abstract ``type``: string  with get, set

type [<AllowNullLiteral>] MirrorelementOptions =
    inherit GeometryElementOptions
    abstract point: PointOptions  with get, set
    abstract center: PointOptions  with get, set
    /// Type, used for transformations
    abstract ``type``: string  with get, set

type [<AllowNullLiteral>] Normal =
    inherit Line
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: NormalAttributes -> Normal

and [<AllowNullLiteral>] NormalAttributes =
    inherit LineAttributes
    abstract point: PointAttributes  with get, set

type [<AllowNullLiteral>] NormalOptions =
    inherit LineOptions
    abstract point: PointOptions  with get, set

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
    abstract point: PointAttributes  with get, set

type [<AllowNullLiteral>] ParallelOptions =
    inherit LineOptions
    abstract point: PointOptions  with get, set

/// This element is used to provide a constructor for a generic conic section uniquely defined by five points.
type [<AllowNullLiteral>] Conic =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: ConicAttributes -> Conic

and [<AllowNullLiteral>] ConicAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] ConicOptions =
    inherit CurveOptions
    abstract foci: PointOptions  with get, set
    abstract center: PointOptions  with get, set
    abstract point: PointOptions  with get, set
    abstract line: LineAttributes  with get, set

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
    abstract anglePoint: PointOptions  with get, set
    abstract arc: ArcOptions  with get, set
    abstract center: PointOptions  with get, set
    abstract highlightOnSector: bool  with get, set
    abstract radiuspoint: PointOptions  with get, set
    abstract selection: string  with get, set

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
    abstract arc: ArcAttributes  with get, set
    abstract dot: PointAttributes  with get, set
    abstract label: LabelOptions  with get, set
    /// Sensitivity (in degrees) to declare an angle as right angle.
    /// If the angle measure is inside this distance from a right angle, the orthoType of the angle is used for display.
    /// Default Value: 1.0
    abstract orthoSensitivity: float  with get, set
    /// Display type of the angle field in case of a right angle.
    /// Default Value: 'square'
    abstract orthoType: AngleAttributesOrthoType  with get, set
    [<Obsolete("")>]
    abstract pointsquare: PointAttributes  with get, set
    /// Radius of the sector, displaying the angle.
    /// Default Value: 1.0
    abstract radius: float  with get, set
    abstract radiuspoint: PointAttributes  with get, set
    /// Display type of the angle field.
    /// Default Value: 'sector'
    abstract ``type``: AngleAttributesOrthoType  with get, set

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
    abstract arc: ArcOptions  with get, set
    abstract dot: PointOptions  with get, set
    abstract label: LabelOptions  with get, set
    /// Sensitivity (in degrees) to declare an angle as right angle.
    abstract orthoSensitivity: float  with get, set
    /// Display type of the angle field in case of a right angle.
    abstract orthoType: AngleOptionsOrthoType  with get, set
    [<Obsolete("")>]
    abstract pointsquare: PointOptions  with get, set
    /// Radius of the sector, displaying the angle.
    abstract radius: float  with get, set
    abstract radiuspoint: PointOptions  with get, set
    /// Display type of the angle field.
    abstract ``type``: string  with get, set

type [<AllowNullLiteral>] Functiongraph =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: FunctiongraphAttributes -> Functiongraph

and [<AllowNullLiteral>] FunctiongraphAttributes =
    inherit GeometryElementAttributes
    abstract label: LabelOptions  with get, set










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
    abstract point: PointAttributes  with get, set

type [<AllowNullLiteral>] PerpendicularSegmentOptions =
    inherit SegmentOptions
    abstract point: PointOptions  with get, set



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
    abstract fixedTicks: ResizeArray<float>  with get, set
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
    abstract disabled: bool  with get, set
    abstract maxlength: float  with get, set

type [<AllowNullLiteral>] Integral =
    inherit Curve
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: IntegralAttributes -> Integral

and [<AllowNullLiteral>] IntegralAttributes =
    inherit CurveAttributes
    abstract baseLeft: PointAttributes  with get, set
    abstract baseRight: PointAttributes  with get, set
    abstract curveLeft: CurveAttributes  with get, set
    abstract curveRight: CurveAttributes  with get, set

and [<AllowNullLiteral>] IntegralOptions =
    inherit CurveOptions
    abstract axis: IntegralOptionsAxis  with get, set
    abstract baseLeft: PointOptions  with get, set
    abstract baseRight: PointOptions  with get, set
    abstract curveLeft: CurveOptions  with get, set
    abstract curveRight: CurveOptions  with get, set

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
    abstract baseline: LineAttributes  with get, set
    /// The number of digits of the slider value displayed in the optional text.
    /// The default value is 2.
    abstract digits: float  with get, set
    /// Attributes for the highlighting line of the slider.
    abstract highline: LineAttributes  with get, set
    /// Attributes for the slider label.
    abstract label: LabelOptions  with get, set
    abstract firstArrow: U2<bool, ArrowSpecification>  with get, set
    abstract lastArrow: U2<bool, ArrowSpecification>  with get, set
    /// If true, 'up' events on the baseline will trigger slider moves.
    abstract moveOnUp: bool  with get, set
    /// Attributes for first (left) helper point defining the slider position.
    abstract point1: PointAttributes  with get, set
    /// Attributes for second (right) helper point defining the slider position.
    abstract point2: PointAttributes  with get, set
    /// If not null, this is appended to the value and to unitLabel in the slider label.
    /// Possible types: string, number or function.
    abstract postLabel: U4<string, StringFunction, float, NumberFunction>  with get, set
    abstract showInfobox: bool  with get, set
    /// Size of slider point.
    /// Default Value: 2
    abstract size: float  with get, set
    /// The slider only returns integer multiples of this value, e.g. for discrete values set this property to 1.
    /// For continuous results set this to -1.
    abstract snapWidth: float  with get, set
    /// If not null, this replaces the part "name = " in the slider label.
    /// Possible types: string, number or function.
    abstract suffixLabel: U4<string, StringFunction, float, NumberFunction>  with get, set
    /// Attributes for the ticks of the base line of the slider.
    abstract ticks: TicksAttributes  with get, set
    /// If not null, this is appended to the value in the slider label.
    /// Possible types: string, number or function.
    abstract unitLabel: U4<string, StringFunction, float, NumberFunction>  with get, set
    /// Show slider label.
    abstract withLabel: bool  with get, set
    /// Show slider ticks.
    abstract withTicks: bool  with get, set

type [<AllowNullLiteral>] SliderOptions =
    inherit GeometryElementAttributes
    abstract anchorX: AnchorX  with get, set
    abstract anchorY: AnchorY  with get, set
    abstract baseline: LineOptions  with get, set
    abstract highline: LineOptions  with get, set
    abstract display: string  with get, set
    abstract firstArrow: U2<bool, ArrowSpecification>  with get, set
    abstract lastArrow: U2<bool, ArrowSpecification>  with get, set
    abstract label: LabelOptions  with get, set
    abstract moveOnUp: bool  with get, set
    abstract digits: float  with get, set
    abstract point1: PointOptions  with get, set
    abstract point2: PointOptions  with get, set
    abstract postLabel: U4<string, StringFunction, float, NumberFunction>  with get, set
    abstract showInfobox: bool  with get, set
    abstract size: float  with get, set
    abstract snapWidth: float  with get, set
    abstract step: float  with get, set
    abstract suffixLabel: U4<string, StringFunction, float, NumberFunction>  with get, set
    abstract ticks: TicksOptions  with get, set
    abstract unitLabel: U4<string, StringFunction, float, NumberFunction>  with get, set
    abstract widthOut: float  with get, set
    abstract widthRange: float  with get, set
    abstract withTicks: bool  with get, set

type [<AllowNullLiteral>] Slopetriangle =
    inherit Line
    /// Sets an arbitrary number of attributes.
    abstract setAttribute: attributes: SlopetriangleAttributes -> Slopetriangle

and [<AllowNullLiteral>] SlopetriangleAttributes =
    inherit LineAttributes
    abstract baseline: LineAttributes  with get, set
    abstract basepoint: PointAttributes  with get, set
    abstract borders: LineAttributes  with get, set
    abstract glider: GliderAttributes  with get, set
    /// Attributes for the line label.
    abstract label: obj  with get, set
    abstract tangent: LineAttributes  with get, set
    abstract toppoint: PointAttributes  with get, set

type [<AllowNullLiteral>] SlopetriangleOptions =
    inherit LineOptions
    abstract baseline: LineOptions  with get, set
    abstract basepoint: PointOptions  with get, set
    abstract borders: LineOptions  with get, set
    abstract glider: GliderOptions  with get, set
    abstract tangent: LineOptions  with get, set
    abstract topPoint: PointOptions  with get, set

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
    abstract firstArrow: U2<bool, ArrowSpecification>  with get, set
    abstract lastArrow: U2<bool, ArrowSpecification>  with get, set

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
    abstract point: PointAttributes  with get, set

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

type [<StringEnum; LowerCaseFirst>] ChartStyle =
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
    abstract disabled: bool  with get, set

type [<AllowNullLiteral>] Cardinalspline =
    inherit Curve

type [<AllowNullLiteral>] CardinalsplineAttributes =
    inherit CurveAttributes
    abstract createPoints: bool  with get, set
    abstract isArrayOfCoordinates: bool  with get, set
    abstract points: PointAttributes  with get, set

type [<AllowNullLiteral>] CardinalsplineOptions =
    inherit CurveOptions
    abstract createPoints: bool  with get, set
    abstract isArrayOfCoordinates: bool  with get, set
    abstract points: PointOptions  with get, set

type [<AllowNullLiteral>] Chart =
    inherit GeometryElement

type [<AllowNullLiteral>] ChartAttributes =
    inherit GeometryElementAttributes
    abstract center: PointSpecification  with get, set
    abstract chartStyle: ChartStyle with get, set
    abstract colors: ResizeArray<string>  with get, set
    abstract fillcolor: string  with get, set
    /// Gradient type.
    abstract gradient: string  with get, set
    abstract highlightcolors: ResizeArray<string>  with get, set
    abstract highlightonsector: bool  with get, set
    abstract highlightbysize: bool  with get, set
    abstract label: LabelOptions  with get, set
    abstract labels: ResizeArray<string>  with get, set
    abstract withLines: bool  with get, set

type [<AllowNullLiteral>] Checkbox =
    inherit Text
    abstract rendNodeCheckbox: HTMLInputElement with get, set
    abstract Value: unit -> bool

type [<AllowNullLiteral>] CheckboxAttributes =
    inherit TextAttributes
    abstract ``checked``: bool  with get, set


type [<AllowNullLiteral>] CircumcircleSector =
    inherit Sector

type [<AllowNullLiteral>] CircumcircleSectorAttributes =
    inherit SectorAttributes

type [<AllowNullLiteral>] CircumcircleSectorOptions =
    inherit SectorOptions
    abstract useDirection: bool  with get, set
    abstract point: PointOptions  with get, set

type [<AllowNullLiteral>] Comb =
    inherit Curve

type [<AllowNullLiteral>] Derivative =
    inherit Curve

type [<AllowNullLiteral>] CombAttributes =
    inherit CurveAttributes
    abstract angle: float  with get, set
    abstract curve: CurveAttributes  with get, set
    abstract point1: PointAttributes  with get, set
    abstract point2: PointAttributes  with get, set
    abstract frequency: float  with get, set
    abstract reverse: bool  with get, set
    abstract width: float  with get, set

type [<AllowNullLiteral>] CombOptions =
    inherit CurveOptions
    abstract angle: float  with get, set
    abstract curve: CurveOptions  with get, set
    abstract point1: PointOptions  with get, set
    abstract point2: PointOptions  with get, set
    abstract frequency: float  with get, set
    abstract reverse: bool  with get, set
    abstract width: float  with get, set
    /// Control the attribute "disabled" of the HTML checkbox.
    /// Default value is false.
    abstract disabled: bool  with get, set

type [<AllowNullLiteral>] LayerOptions =
    abstract numlayers: float  with get, set
    abstract text: float  with get, set
    abstract point: float  with get, set
    abstract glider: float  with get, set
    abstract arc: float  with get, set
    abstract line: float  with get, set
    abstract circle: float  with get, set
    abstract curve: float  with get, set
    abstract turtle: float  with get, set
    abstract polygon: float  with get, set
    abstract sector: float  with get, set
    abstract angle: float  with get, set
    abstract integral: float  with get, set
    abstract axis: float  with get, set
    abstract ticks: float  with get, set
    abstract grid: float  with get, set
    abstract image: float  with get, set
    abstract trace: float  with get, set
    abstract unused0: float  with get, set
    abstract unused1: float  with get, set
    abstract unused2: float  with get, set
    abstract unused3: float  with get, set
    abstract unused4: float  with get, set
    abstract unused5: float  with get, set
    abstract unused6: float  with get, set
    abstract unused7: float  with get, set
    abstract unused8: float  with get, set
    abstract unused9: float  with get, set

type [<AllowNullLiteral>] NavbarOptions =
    /// Default is '#333333'.
    abstract strokeColor: string  with get, set
    /// Default is 'transparent'.
    abstract fillColor: string  with get, set
    /// Default is '#aaaaaa'.
    abstract highlightFillColor: string  with get, set
    /// Default is '2px'.
    abstract padding: string  with get, set
    /// Default is 'absolute'.
    abstract position: string  with get, set
    /// Default is '14px'.
    abstract fontSize: string  with get, set
    /// Default is 'pointer'.
    abstract cursor: string  with get, set
    /// Default is '100'.
    abstract zIndex: string  with get, set
    /// Default is '5px'.
    abstract right: string  with get, set
    /// Default is '5px'.
    abstract bottom: string  with get, set


type [<AllowNullLiteral>] TapemeasureAttributes =
    inherit LineAttributes
    abstract label: LabelOptions  with get, set
    abstract point1: PointAttributes  with get, set
    abstract point2: PointAttributes  with get, set
    abstract digits: float  with get, set
    abstract ticks: TicksAttributes  with get, set
    abstract withLabel: bool  with get, set
    abstract withTicks: bool  with get, set

type [<AllowNullLiteral>] TapemeasureOptions =
    inherit LineOptions
    abstract digits: float  with get, set

type [<AllowNullLiteral>] Tracecurve =
    inherit Curve

type [<AllowNullLiteral>] TracecurveAttributes =
    inherit CurveAttributes
    abstract numberPoints: float  with get, set

type [<AllowNullLiteral>] TracecurveOptions =
    inherit CurveOptions
    abstract numberPoints: float  with get, set

type [<StringEnum>] [<RequireQualifiedAccess>] TransformationType =
    | Generic
    | Reflect
    | Rotate
    | Scale
    | Shear
    | Translate

type [<AllowNullLiteral>] TurtleOptions =
    inherit GeometryElementOptions
    abstract arrow: ArrowOptions  with get, set

type [<AllowNullLiteral>] GeometryElement3D =
    inherit GeometryElement

type [<AllowNullLiteral>] Curve3DAttributes =
    inherit CurveAttributes

type [<AllowNullLiteral>] Curve3D =
    inherit Curve

type [<AllowNullLiteral>] ParametricSurface3D =
    inherit GeometryElement3D
    
type [<AllowNullLiteral>] Functiongraph3D =
    inherit ParametricSurface3D

type [<AllowNullLiteral>] Line3DAttributes =
    inherit LineAttributes

type [<AllowNullLiteral>] Line3D =
    inherit Line

type [<AllowNullLiteral>] Plane3DAttributes =
    inherit GeometryElementAttributes
    abstract mesh3d: {| visible: bool option |} option with get, set

type [<AllowNullLiteral>] Plane3D =
    inherit GeometryElement

type [<AllowNullLiteral>] Point3DAttributes =
    inherit GeometryElementAttributes

type [<AllowNullLiteral>] Point3D =
    abstract X: unit -> float
    abstract Y: unit -> float
    abstract Z: unit -> float

type [<AllowNullLiteral>] View3DAttributes =
    inherit GeometryElementAttributes
    abstract axesPosition: string option with get, set
    abstract xAxis: Line3DAttributes option with get, set
    abstract xPlaneFront: Plane3DAttributes option with get, set
    abstract xPlaneFrontYAxis: Plane3DAttributes option with get, set
    abstract xPlaneFrontZAxis: Plane3DAttributes option with get, set
    abstract xPlaneRear: Plane3DAttributes option with get, set
    abstract xPlaneRearYAxis: Plane3DAttributes option with get, set
    abstract xPlaneRearZAxis: Plane3DAttributes option with get, set
    abstract yAxis: Line3DAttributes option with get, set
    abstract yPlaneFront: Plane3DAttributes option with get, set
    abstract yPlaneFrontXAxis: Plane3DAttributes option with get, set
    abstract yPlaneFrontZAxis: Plane3DAttributes option with get, set
    abstract yPlaneRear: Plane3DAttributes option with get, set
    abstract yPlaneRearXAxis: Plane3DAttributes option with get, set
    abstract yPlaneRearZAxis: Plane3DAttributes option with get, set
    abstract zAxis: Line3DAttributes option with get, set
    abstract zPlaneFront: Plane3DAttributes option with get, set
    abstract zPlaneFrontXAxis: Plane3DAttributes option with get, set
    abstract zPlaneFrontYAxis: Plane3DAttributes option with get, set
    abstract zPlaneRear: Plane3DAttributes option with get, set
    abstract zPlaneRearXAxis: Plane3DAttributes option with get, set
    abstract zPlaneRearYAxis: Plane3DAttributes option with get, set

type [<AllowNullLiteral>] View3D =
    inherit GeometryElement
    abstract add: el: obj -> unit
    [<Emit("{0}.create('functiongraph3d', [{1}, {2}, {3}], {4})")>]
    abstract createFunctiongraph3D: ((float*float)->float)->float[]->float[]->obj->Functiongraph3D
    abstract update: unit -> View3D
    abstract updateRenderer: unit -> View3D
    abstract project3DTo2D: x: float * y: float * z: float -> float * float * float
    abstract project3DToCube: c3d: ResizeArray<float> -> ResizeArray<float>
    abstract intersectionLineCube: p: ResizeArray<float> * d: ResizeArray<float> * r: float -> float
    abstract isInCube: q: ResizeArray<float> -> bool
    abstract intersectionPlanePlane: plane1: obj * plane2: obj * ?d: float -> ResizeArray<obj>
    abstract getMesh: X: obj * Y: obj * Z: obj * interval_u: obj * interval_v: obj -> ResizeArray<obj> * ResizeArray<obj>
    abstract animateAzimuth: unit -> unit
    abstract stopAzimuth: unit -> unit





type [<JS; AllowNullLiteral>] JXGOptions =
    abstract angle: AngleOptions with get, set
    abstract arc: ArcAttributes with get, set
    abstract arrow: ArrowAttributes with get, set
    abstract axis: AxisAttributes with get, set
    abstract bisector: BisectorAttributes with get, set
    abstract bisectorlines: {| line1: BisectorAttributes ; line2: BisectorAttributes  |} with get, set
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
    abstract jc: {| enabled: bool ; compile: bool  |} with get, set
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
    abstract takeSizeFromFile: bool  with get, set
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