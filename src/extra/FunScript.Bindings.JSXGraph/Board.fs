namespace FunScript.Bindings.JSXGraph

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
 abstract anchorX: AnchorX option with get, set
 abstract anchorY: AnchorY option with get, set
 abstract autoPosition: bool option with get, set
 abstract color: string option with get, set
 abstract display: string option with get, set
 abstract ``fixed``: bool option with get, set
 abstract fontSize: float option with get, set
 abstract highlight: bool option with get, set
 abstract highlightStrokeColor: string option with get, set
 abstract highlightStrokeOpacity: float option with get, set
 abstract layer: float option with get, set
 abstract needsRegularUpdate: bool option with get, set
 /// Label offset from the label anchor. The label anchor is determined by position.
 abstract offset: (float * float) option with get, set
 abstract parse: bool option with get, set
 /// Determines the label anchor.
 abstract position: LabelOptionsPosition option with get, set
 abstract strokeColor: string option with get, set
 abstract strokeOpacity: float option with get, set
 abstract useMathJax: bool option with get, set
 abstract visible: U2<bool, string> option with get, set
type [<AllowNullLiteral>] AxisTicks =
    abstract anchorX: AnchorX option with get, set
    abstract anchorY: AnchorY option with get, set
    abstract label: LabelOptions option with get, set
    abstract drawZero: bool option with get, set
    abstract visible: string option with get, set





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
    abstract scale: float option with get, set
    /// format of the sceenshot image.
    abstract ``type``: string option with get, set
    /// Unicode symbol which is shown in the navigation bar. Default: '\u2318'
    abstract symbol: string option with get, set
    /// CSS rules to format the div element containing the screen shot image
    abstract css: string option with get, set
    /// CSS rules to format the close button of the div element containing the screen shot image
    abstract cssButton: string option with get, set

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
    abstract drag: {| enabled: bool option |} with get, set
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
    abstract pan: {| needShift: bool option; needTwoFingers: bool option; enabled: bool option |} with get, set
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
    abstract resize: {| enabled: bool option; throttle: float |} with get, set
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

and [<AllowNullLiteral>] BoardAttributesSelection =
    abstract enabled: bool option with get, set
    abstract fillColor: string option with get, set
    abstract name: string option with get, set
    abstract needShift: bool option with get, set
    abstract needCtrl: bool option with get, set
    abstract vertices: PointAttributes option with get, set
    abstract visible: bool option with get, set
    abstract withLines: bool option with get, set

and [<AllowNullLiteral>] Board =
    /// <param name="event" />
    /// <param name="handler" />
    /// <param name="context" />
    abstract addEvent: ``event``: string * handler: (PointerEvent -> unit) * ?context: BoardAddEventContext -> BoardAddEventReturn
    abstract animationObjects: obj with get, set
    abstract attr: BoardAttributes with get, set
    abstract BOARD_MODE_DRAG: float with get, set
    abstract BOARD_MODE_MOVE_ORIGIN: float with get, set
    abstract BOARD_MODE_NONE: float with get, set
    abstract BOARD_MODE_ZOOM: float with get, set
    abstract BOARD_QUALITY_HIGH: float with get, set
    abstract BOARD_QUALITY_LOW: float with get, set
    abstract canvasHeight: float with get, set
    abstract canvasWidth: float with get, set
    /// The HTML id of the HTML element containing the board.
    abstract container: string with get, set
    /// The HTML element containing the board.
    abstract containerObj: HTMLDivElement with get, set
    /// Cached result of getCoordsTopLeftCorner for touch/mouseMove-Events to save some DOM operations.
    abstract cPos: ResizeArray<obj> with get, set
    /// The current color blindness deficiency.
    /// If color blindness is not emulated at the moment, it's value is 'none'.
    abstract currentCBDef: U2<string, string> with get, set
    abstract defaultAxes: obj with get, set
    /// An array containing all other boards that are updated after this board has been updated.
    abstract dependentBoards: ResizeArray<Board> with get, set
    /// Dimension of the board. Default value is 2.
    abstract dimension: float with get, set
    /// Collects all elements that triggered a mouse down event.
    abstract downObjects: obj with get, set
    /// The distance from the mouse to the dragged object in x direction when the user clicked the mouse button.
    abstract drag_dx: float with get, set
    /// The distance from the mouse to the dragged object in y direction when the user clicked the mouse button.
    abstract drag_dy: float with get, set
    /// The last position where a drag event has been fired.
    abstract drag_position: float * float with get, set
    /// An associative array to store the objects of the board by name.
    /// The name of the object is the key and value is a reference to the object.
    abstract elementsByName: BoardElementsByName with get, set
    /// If GEONExT constructions are displayed, then this property should be set to true.
    /// At the moment there should be no difference. But this may change.
    abstract geonextCompatibilityMode: bool with get, set
    /// Grids keeps track of all grids attached to this board.
    abstract grids: ResizeArray<obj> with get, set
    /// An associative array containing all groups belonging to the board.
    /// Key is the id of the group and value is a reference to the object.
    abstract groups: BoardGroups with get, set
    abstract hasGrid: bool option with get, set
    /// A flag which tells if the board registers mouse events.
    /// 
    /// Default is false.
    abstract hasMouseHandlers: bool with get, set
    /// A flag which tells if the board the mouseUp event registered.
    /// 
    /// Default is false.
    abstract hasMouseUp: bool with get, set
    /// A flag which stores if the board registered pointer events.
    /// 
    /// Default is false.
    abstract hasPointerHandlers: bool with get, set
    /// A flag which tells if the board has a pointerUp event registered.
    abstract hasPointerUp: bool with get, set
    /// A flag which indicates whether the touchEnd event is registered.
    abstract hasTouchEnd: bool with get, set
    /// A flag which tells if the board registers touch events.
    abstract hasTouchHandlers: bool with get, set
    /// An associative array containing all highlighted elements belonging to the board.
    abstract highlightedObjects: BoardHighlightedObjects with get, set
    /// Information box close to points in which the coordinates of the point are displayed.
    /// Uses CSS class .JXGinfobox.
    abstract infobox: Text with get, set
    /// During the update process this is set to false to prevent an endless loop.
    abstract inUpdate: bool with get, set
    /// A flag which tells us if the user is selecting.
    abstract isSelecting: bool with get, set
    /// If true updates are skipped.
    abstract isSuspendedRedraw: bool with get, set
    /// Keep aspect ratio if bounding box is set and the width/height ratio differs from the width/height ratio of the canvas.
    abstract keepaspectratio: bool with get, set
    /// The mode the board is currently in.
    abstract mode: float with get, set
    /// Reference to the object that is dragged with the mouse on the board.
    abstract mouse: obj with get, set
    /// Full updates are needed after zoom and axis translates.
    /// This saves some time during an update.
    abstract needsFullUpdate: bool with get, set
    /// Number of objects ever created on this board.
    /// This includes every object, even invisible and deleted ones.
    abstract numObjects: float with get, set
    /// An associative array containing all geometric objects belonging to the board.
    /// Key is the id of the object and value is a reference to the object.
    abstract objects: BoardObjects with get, set
    /// An array containing all geometric objects on the board in the order of construction.
    abstract objectsList: ResizeArray<obj> with get, set
    //abstract off: unit->unit with get, set
    /// Coordinates of the boards origin.
    /// This a object with the two properties usrCoords and scrCoords.
    /// usrCoords always equals [1, 0, 0].
    /// scrCoords stores the boards origin in homogeneous screen coordinates.
    abstract origin: {| usrCoords: float * float * float; scrCoords: float * float * float |} with get, set
    /// Contains the last time (epoch, msec) since the last getCoordsTopLeftCorner call which was not thrown away.
    abstract positionAccessLast: float with get, set
    /// If reducedUpdate is set to true then only the dragged element and few (e.g. 2) following elements are updated during mouse move.
    /// On mouse up the whole construction is updated.
    /// This enables us to be fast even on very slow devices.
    /// 
    /// Default is false.
    abstract reducedUpdate: bool with get, set
    //abstract removeEvent: unit->unit with get,set
    /// If reducedUpdate is set to true then only the dragged element and few (e.g. 2) following elements are updated during mouse move.
    /// On mouse up the whole construction is updated.
    /// This enables us to be fast even on very slow devices.
    /// 
    abstract removeEvent: Function with get, set
    /// JessieCode
    
    //abstract jc: JessieCode with get, set
    
    //abstract options: JXGSettings with get, set
    
    abstract renderer: {| dumpToCanvas: string -> unit; dumpToDataURI: unit -> string |} with get, set
    /// A bounding box for the selection.
    abstract selectingBox: float * float * float * float with get, set
    /// A flag which tells us if the board is in the selecting mode.
    abstract selectingMode: bool with get, set
    /// Keeps track on touched elements, like JXG.Board#mouse does for mouse events.
    abstract touches: ResizeArray<obj> with get, set
    /// Contains the last time (epoch, msec) since the last touchMove event which was not thrown away or since touchStart because Android's Webkit browser fires too much of them.
    abstract touchMoveLast: float with get, set
    abstract takeSizeFromFile: bool with get, set
    /// The number of pixels which represent one unit in user-coordinates in x direction.
    abstract unitX: float with get, set
    /// The number of pixels which represent one unit in user-coordinates in y direction.
    abstract unitY: float with get, set
    /// The update quality of the board.
    abstract updateQuality: float with get, set
    /// Zoom factor in the X direction.
    abstract zoomX: float with get, set
    /// Zoom factor in the Y direction.
    abstract zoomY: float with get, set
/// This is the basic class for geometry elements like points, circles and lines.
and [<AllowNullLiteral>] GeometryElement =
    /// Reference to the board associated with the element.
    abstract board: Board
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
    abstract label: Text option with get, set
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
    abstract getAttribute: key: string -> obj option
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
    abstract attractorDistance: float option with get, set
    /// List of attractor elements.
    /// If the distance of the point is less than attractorDistance the point is made to glider of this element.
    /// Default Value: empty
    abstract attractors: ResizeArray<obj option> option with get, set
    /// Unit for attractorDistance and snatchDistance, used for magnetized points and for snapToPoints.
    /// Default Value: 'user'
    abstract attractorUnit: PointAttributesAttractorUnit option with get, set
    /// ???
    abstract color: string option with get, set
    /// There are different point styles which differ in appearance.
    abstract face: FaceType option with get, set
    /// ???
    abstract highlight: obj option with get, set
    /// List of elements which are ignored by snapToPoints.
    abstract ignoredSnapToPoints: ResizeArray<GeometryElement> option with get, set
    /// Truncating rule for the digits in the infobox.
    /// 'auto' - done automatically.
    /// 'none' - no truncation.
    /// number: truncate after the specified number of digits with JXG.toFixed().
    /// Default: 'auto'
    abstract infoboxDigits: U2<float, string> option with get, set
    /// ???
    abstract label: LabelOptions option with get, set
    /// ???
    abstract radius: float option with get, set
    /// If true, the infobox is shown on mouse over, else not.
    /// Default: true.
    abstract showInfobox: bool option with get, set
    /// Size of a point, either in pixel or user coordinates.
    /// Means radius resp. half the width of a point (depending on the face).
    /// Default Value: 3
    abstract size: float option with get, set
    /// Unit for size.
    /// Default Value: 'screen'
    abstract sizeUnit: PointAttributesAttractorUnit option with get, set
    /// <summary>
    /// Defines together with <c>snapSizeY</c> the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default x axes of the board.
    /// Default Value: 1
    /// </summary>
    abstract snapSizeX: float option with get, set
    /// <summary>
    /// Defines together with <c>snapSizeX</c> the grid the point snaps on to.
    /// The point will only snap on integer multiples to snapSizeX in x and snapSizeY in y direction.
    /// If this value is equal to or less than 0, it will use the grid displayed by the major ticks of the default ticks of the default y axes of the board.
    /// Default Value: 1
    /// </summary>
    abstract snapSizeY: float option with get, set
    /// <summary>
    /// If set to true, the point will snap to a grid defined by <c>snapSizeX</c> and <c>snapSizeY</c>.
    /// Default Value: false
    /// </summary>
    abstract snapToGrid: bool option with get, set
    /// <summary>
    /// If set to true, the point will snap to the nearest point in distance of <c>attractorDistance</c>.
    /// Default Value: false
    /// </summary>
    abstract snapToPoints: bool option with get, set
    /// If the distance of the point to one of its attractors is at least this number the point will be released from being a glider on the attracting element.
    /// Default Value 0
    abstract snatchDistance: float option with get, set
    /// This attribute was used to determined the point layout.
    /// It was derived from GEONExT and was replaced by Point#face and Point#size.
    /// Default Value: 5
    abstract style: float option with get, set
    /// If true, the point size changes on zoom events.
    /// Default Value: false
    abstract zoom: bool option with get, set

and [<AllowNullLiteral>] CoordsElementAttributes =
    inherit GeometryElementAttributes
    abstract slideObject: GeometryElement option with get, set



and [<AllowNullLiteral>] GroupAttributes =
    inherit GeometryElementAttributes
    abstract size: float option with get, set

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
    abstract interpolate: bool option with get, set

/// Options for the CoordsElement moveTo method.
and [<AllowNullLiteral>] MoveToOptions =
    /// A function that is called as soon as the animation is finished.
    abstract callback: unit -> unit
    /// Animation effects like speed fade in and out.
    /// possible values are '<>' for speed increase on start and slow down at the end (default) and '--' for constant speed during the whole animation.
    abstract effect: MoveToOptionsEffect option with get, set

/// Options for the CoordsElement visit method.
and [<AllowNullLiteral>] VisitOptions =
    /// A function that is called as soon as the animation is finished.
    abstract callback: unit -> unit
    /// Animation effects like speed fade in and out.
    /// possible values are '<>' for speed increase on start and slow down at the end (default) and '--' for constant speed during the whole animation.
    /// Default is '<>'.
    abstract effect: MoveToOptionsEffect option with get, set
    /// How often this animation should be repeated.
    /// Default is 1.
    abstract repeat: float option with get, set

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
    abstract board: Board with get, set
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
    [<Emit("$0($1...)")>] abstract Invoke: unit -> obj option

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
    abstract color: string option with get, set
    /// Determines the elements border-style.
    /// Possible values are:
    /// 0 for a solid line,
    /// 1 for a dotted line,
    /// 2 for a line with small dashes,
    /// 3 for a line with medium dashes,
    /// 4 for a line with big dashes,
    /// 5 for a line with alternating medium and big dashes and large gaps, and
    /// 6 for a line with alternating medium and big dashes and small gaps.
    abstract dash: U2<float, string> option with get, set
    /// If true the element will be drawn in grey scale colors to visualize that it's only a draft.
    abstract draft: U2<bool, GeometryElementAttributes> option with get, set
    /// ???
    abstract dragToTopOfLayer: bool option with get, set
    /// The fill color of this geometry element.
    abstract fillColor: string option with get, set
    /// Opacity for fill color.
    abstract fillOpacity: U2<float, NumberFunction> option with get, set
    /// If true, the element is fixed and can not be dragged around.
    abstract ``fixed``: bool option with get, set
    /// If true the element is fixed and can not be dragged around. The element
    /// will even stay at its position on zoom and moveOrigin events.
    /// Only free elements like points, texts, curves can be frozen.
    abstract frozen: bool option with get, set
    /// Gradient type.
    abstract gradient: GeometryElementAttributesGradient option with get, set
    /// Angle (in radians) of the gradiant in case the gradient is of type 'linear'. If the angle is 0, the first color is on
    /// the left and the second color is on the right. If the angle is pi/4 the first color is on top and the second
    /// color at the bottom.
    /// 
    /// default 0
    abstract gradientAngle: U2<float, NumberFunction> option with get, set
    /// From the SVG specification: ‘cx’, ‘cy’ and ‘r’ define the largest (i.e., outermost) circle for the radial gradient.
    /// The gradient will be drawn such that the 100% gradient stop is mapped to the perimeter of this largest
    /// (i.e., outermost) circle. For radial gradients in canvas this is the value 'x1'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientCX: obj option with get, set
    /// From the SVG specification: ‘cx’, ‘cy’ and ‘r’ define the largest (i.e., outermost) circle for the radial gradient.
    /// The gradient will be drawn such that the 100% gradient stop is mapped to the perimeter of this largest
    /// (i.e., outermost) circle. For radial gradients in canvas this is the value 'y1'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientCY: obj option with get, set
    /// The gradientEndOffset attribute is a number (ranging from 0 to 1) which indicates where the second
    /// gradient stop is placed, see the SVG specification for more information. For linear gradients, this attribute
    /// represents a location along the gradient vector. For radial gradients, it represents a percentage distance
    /// from (fx,fy) to the edge of the outermost/largest circle.
    /// 
    /// default 1.0
    abstract gradientEndOffset: obj option with get, set
    /// This attribute defines the radius of the start circle of the radial gradient. The gradient will be drawn such
    /// that the 0% <stop> is mapped to the perimeter of the start circle. For radial gradients in canvas this is the
    /// value 'r0'. Takes a value between 0 and 1.
    /// 
    /// default 0.0
    abstract gradientFR: obj option with get, set
    /// ‘fx’ and ‘fy’ define the focal point for the radial gradient. The gradient will be drawn such that the 0%
    /// gradient stop is mapped to (fx, fy). For radial gradients in canvas this is the value 'x0'. Takes a value
    /// between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientFX: obj option with get, set
    /// y-coordinate of the circle center for the second color in case of gradient 'radial'. (The attribute fy in SVG)
    /// For radial gradients in canvas this is the value 'y0'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientFY: obj option with get, set
    /// From the SVG specification: ‘cx’, ‘cy’ and ‘r’ define the largest (i.e., outermost) circle for the radial gradient.
    /// The gradient will be drawn such that the 100% gradient stop is mapped to the perimeter of this largest
    /// (i.e., outermost) circle. For radial gradients in canvas this is the value 'r1'. Takes a value between 0 and 1.
    /// 
    /// default 0.5
    abstract gradientR: obj option with get, set
    /// Second color for gradient.
    /// 
    /// default '#ffffff'
    abstract gradientSecondColor: obj option with get, set
    /// Opacity of second gradient color. Takes a value between 0 and 1.
    /// 
    /// default 1
    abstract gradientSecondOpacity: obj option with get, set
    /// The gradientStartOffset attribute is a number (ranging from 0 to 1) which indicates where the first
    /// gradient stop is placed, see the SVG specification for more information. For linear gradients, this attribute
    /// represents a location along the gradient vector. For radial gradients, it represents a percentage distance
    /// from (fx,fy) to the edge of the outermost/largest circle.
    /// 
    /// default 0.0
    abstract gradientStartOffset: obj option with get, set
    abstract highlight: bool option with get, set
    /// The fill color of the given geometry element when the mouse is pointed over it.
    abstract highlightFillColor: string option with get, set
    /// Opacity for fill color when the object is highlighted.
    abstract highlightFillOpacity: float option with get, set
    /// The stroke color of the given geometry element when the user moves the mouse over it.
    abstract highlightStrokeColor: string option with get, set
    /// Opacity for stroke color when the object is highlighted.
    abstract highlightStrokeOpacity: float option with get, set
    /// Width of the element's stroke when the mouse is pointed over it.
    abstract highlightStrokeWidth: float option with get, set
    /// <summary>???</summary>
    abstract isLabel: bool option with get, set
    /// ???
    /// Display layer which will contain the element.
    abstract layer: float option with get, set
    /// Precision options for JSXGraph elements.
    /// This attributes takes either the value 'inherit' or an object of the form:
    /// <pre>
    /// precision: {
    ///       touch: 30,
    ///       mouse: 4,
    ///       pen: 4
    /// }
    /// </pre>
    abstract precision: PrecisionOptions option with get, set
    /// ???
    /// Not necessarily unique name for the element.
    abstract name: U2<string, (unit -> string)> option with get, set
    /// If this is set to true, the element is updated in every update
    /// call of the board. If set to false, the element is updated only after
    /// zoom events or more generally, when the bounding box has been changed.
    abstract needsRegularUpdate: bool option with get, set
    /// ???
    abstract opacity: float option with get, set
    /// ???
    /// A private element will be inaccessible in certain environments, e.g. a graphical user interface.
    abstract priv: bool option with get, set
    /// Determines whether two-finger manipulation of this object may change its size.
    /// If set to false, the object is only rotated and translated.
    abstract scalable: bool option with get, set
    /// If true the element will get a shadow.
    abstract shadow: bool option with get, set
    /// Snaps the element or its parents to the grid. Currently only relevant for points, circles,
    /// and lines. Points are snapped to grid directly, on circles and lines it's only the parent
    /// points that are snapped
    abstract snapToGrid: bool option with get, set
    /// The stroke color of the given geometry element.
    abstract strokeColor: U2<string, (unit -> string)> option with get, set
    /// Opacity for element's stroke color.
    abstract strokeOpacity: float option with get, set
    /// Width of the element's stroke.
    abstract strokeWidth: U3<float, NumberFunction, string> option with get, set
    /// ???
    abstract style: U2<float, string> option with get, set
    /// Type, used for transformations
    abstract ``type``: string option with get, set
    /// <summary>
    /// If true the element will be traced, i.e. on every movement the element will be copied
    /// to the background. Use <see cref="JXG.GeometryElement.clearTrace" /> to delete the trace elements.
    /// </summary>
    abstract trace: bool option with get, set
    /// Extra visual properties for traces of an element
    abstract traceAttributes: GeometryElementAttributesTraceAttributes option with get, set
    /// Transition duration (in milliseconds) for color and opacity changes.
    abstract transitionDuration: float option with get, set
    /// If false the element won't be visible on the board, otherwise it is shown.
    abstract visible: U3<bool, BooleanFunction, string> option with get, set
    /// If true, a label will display the element's name.
    abstract withLabel: bool option with get, set


