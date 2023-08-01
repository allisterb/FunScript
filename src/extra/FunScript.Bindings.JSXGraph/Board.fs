namespace FunScript.Bindings.JSXGraph

open FunScript
open FunScript.Bindings

type JessieCodeOptions = {
    enabled: bool
    compiled: bool
}

and [<JS;AllowNullLiteral>] Board =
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
    
    abstract defaultAxes: {|x:Axis; y:Axis|} with get, set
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
    abstract hasGrid: bool  with get, set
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
    abstract options: JXGOptions with get, set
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

    abstract update: unit->unit
    abstract update: GeometryElement->unit