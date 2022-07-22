namespace FunScript.Bindings

open FunScript

[<LowerCaseFirst>]
type BoardAttributes = {
    BoundihgBox: int array
    KeepAspectRatio : bool
    ShowCopyright: bool
    ShowNavigation: bool
    Zoom: JXG.ZoomOptions option
    Pan: JXG.PanOptions option
    Axis: bool
    Grid: bool
    //Regis
}
    
[<RequireQualifiedAccess>]
module JSXGraph =
    let defaultBoardAttrs = { 
        BoundihgBox = [|-5; 5; 5; -5|] 
        KeepAspectRatio = false
        ShowCopyright = false
        ShowNavigation = false
        Zoom = None
        Pan = None
        Axis = false
        Grid = false
    }
    let initBoard:JXG.Board = stub

