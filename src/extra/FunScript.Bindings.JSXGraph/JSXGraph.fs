namespace FunScript.Bindings.JSXGraph

open FunScript
open FunScript.Bindings

(*
[<JS>]
module Globals =
    let defaultBoardInitOptions =
    {
        boundingbox = [|-5; 5; 5; -5|]
        maxBoundingBox = [||]
        zoomFactor = 1.0f
        zoomX = 1.0f
        zoomY = 1.0f
        showCopyright = false
        axis = U2.Case1
        defaultAxes: XYAxesOptions
        showNavigation:bool
        showZoom: bool
        showReload: bool
        showScreenshot: bool
        screenshot: ScreenshotOptions
        showFullscreen: bool
        fullscreen: FullscreenOptions
        showClearTraces: bool
        keepAspectRatio: bool
        ignoreLabels: bool
        maxNameLength: int
        document: bool
        takeFirst: bool
        takeSizeFromFile: bool
        renderer: Renderer
        animationDelay: int
        registerEvents: bool
        minimizeReflow: string
        offsetX: int 
        offsetY: int
        zoom: ZoomOptions
        pan: PanOptions
        selection: SelectionOptions
    }
    *)
[<JS;RequireQualifiedAccess>]
module JXG =
    type JSXGraph() =
        [<Emit("JXG.JSXGraph.initBoard({0}, {1})")>]
        static member initBoard(dx:string, attr:BoardInitOptions) = stub<Board>

