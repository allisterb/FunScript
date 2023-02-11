namespace FunScript.Bindings.JSXGraph

open FunScript

[<JS>]
module Constants =
    // object types
     
    let OBJECT_TYPE_ARC= 1
     
    let OBJECT_TYPE_ARROW= 2
     
    let OBJECT_TYPE_AXIS= 3
     
    let OBJECT_TYPE_AXISPOINT= 4
     
    let OBJECT_TYPE_TICKS= 5
     
    let OBJECT_TYPE_CIRCLE= 6
     
    let OBJECT_TYPE_CONIC= 7
     
    let OBJECT_TYPE_CURVE= 8
     
    let OBJECT_TYPE_GLIDER= 9
     
    let OBJECT_TYPE_IMAGE= 10
     
    let OBJECT_TYPE_LINE= 11
     
    let OBJECT_TYPE_POINT= 12
     
    let OBJECT_TYPE_SLIDER= 13
     
    let OBJECT_TYPE_CAS= 14
     
    let OBJECT_TYPE_GXTCAS= 15
     
    let OBJECT_TYPE_POLYGON= 16
     
    let OBJECT_TYPE_SECTOR= 17
     
    let OBJECT_TYPE_TEXT= 18
     
    let OBJECT_TYPE_ANGLE= 19
     
    let OBJECT_TYPE_INTERSECTION= 20
     
    let OBJECT_TYPE_TURTLE= 21
     
    let OBJECT_TYPE_VECTOR= 22
     
    let OBJECT_TYPE_OPROJECT= 23
     
    let OBJECT_TYPE_GRID= 24
     
    let OBJECT_TYPE_TANGENT= 25
     
    let OBJECT_TYPE_HTMLSLIDER= 26
     
    let OBJECT_TYPE_CHECKBOX= 27
     
    let OBJECT_TYPE_INPUT= 28
     
    let OBJECT_TYPE_BUTTON= 29
     
    let OBJECT_TYPE_TRANSFORMATION= 30

    // object classes
     
    let OBJECT_CLASS_POINT= 1
     
    let OBJECT_CLASS_LINE= 2
     
    let OBJECT_CLASS_CIRCLE= 3
     
    let OBJECT_CLASS_CURVE= 4
     
    let OBJECT_CLASS_AREA= 5
     
    let OBJECT_CLASS_OTHER= 6
     
    let OBJECT_CLASS_TEXT= 7

    // SketchReader constants
     
    let GENTYPE_ABC= 1 // unused
     
    let GENTYPE_AXIS= 2
     
    let GENTYPE_MID= 3
     
    let GENTYPE_REFLECTION= 4
     
    let GENTYPE_MIRRORELEMENT= 5
     
    let GENTYPE_TANGENT= 6
     
    let GENTYPE_PARALLEL= 7
     
    let GENTYPE_BISECTORLINES= 8
     
    let GENTYPE_BOARDIMG= 9
     
    let GENTYPE_BISECTOR= 10
     
    let GENTYPE_NORMAL= 11
     
    let GENTYPE_POINT= 12
     
    let GENTYPE_GLIDER= 13
     
    let GENTYPE_INTERSECTION= 14
     
    let GENTYPE_CIRCLE= 15
     
    let GENTYPE_CIRCLE2POINTS= 16
     
    let GENTYPE_LINE= 17
     
    let GENTYPE_TRIANGLE= 18
     
    let GENTYPE_QUADRILATERAL= 19
     
    let GENTYPE_TEXT= 20
     
    let GENTYPE_POLYGON= 21
     
    let GENTYPE_REGULARPOLYGON= 22
     
    let GENTYPE_SECTOR= 23
     
    let GENTYPE_ANGLE= 24
     
    let GENTYPE_PLOT= 25
     
    let GENTYPE_SLIDER= 26
     
    let GENTYPE_TRUNCATE= 27
     
    let GENTYPE_JCODE= 28
     
    let GENTYPE_MOVEMENT= 29
     
    let GENTYPE_COMBINED= 30
     
    let GENTYPE_RULER= 31
     
    let GENTYPE_SLOPETRIANGLE= 32
     
    let GENTYPE_PERPSEGMENT= 33
     
    let GENTYPE_LABELMOVEMENT= 34
     
    let GENTYPE_VECTOR= 35
     
    let GENTYPE_NONREFLEXANGLE= 36
     
    let GENTYPE_REFLEXANGLE= 37
     
    let GENTYPE_PATH= 38
     
    let GENTYPE_DERIVATIVE= 39
    // 40 // unused ...
     
    let GENTYPE_DELETE= 41
     
    let GENTYPE_COPY= 42
     
    let GENTYPE_MIRROR= 43
     
    let GENTYPE_ROTATE= 44
     
    let GENTYPE_ABLATION= 45
     
    let GENTYPE_MIGRATE= 46
     
    let GENTYPE_VECTORCOPY= 47
     
    let GENTYPE_POLYGONCOPY= 48
//         let GENTYPE_TRANSFORM= 48 // unused
    // 49 ... 50 // unused ...

    // IMPORTANT=
    // ----------
    // For being able to differentiate between the (GUI-specific) CTX and
    // (CORE-specific) non-CTX steps the non-CTX steps MUST NOT be changed
    // to values > 50.

     
    let GENTYPE_CTX_TYPE_G= 51
     
    let GENTYPE_CTX_TYPE_P= 52
     
    let GENTYPE_CTX_TRACE= 53
     
    let GENTYPE_CTX_VISIBILITY= 54
     
    let GENTYPE_CTX_CCVISIBILITY= 55 // unused
     
    let GENTYPE_CTX_MPVISIBILITY= 56
     
    let GENTYPE_CTX_WITHLABEL= 57
     
    let GENTYPE_CTX_LABEL= 58
     
    let GENTYPE_CTX_FIXED= 59
     
    let GENTYPE_CTX_STROKEWIDTH= 60
     
    let GENTYPE_CTX_LABELSIZE= 61
     
    let GENTYPE_CTX_SIZE= 62
     
    let GENTYPE_CTX_FACE= 63
     
    let GENTYPE_CTX_STRAIGHT= 64
     
    let GENTYPE_CTX_ARROW= 65
     
    let GENTYPE_CTX_COLOR= 66
     
    let GENTYPE_CTX_RADIUS= 67
     
    let GENTYPE_CTX_COORDS= 68
     
    let GENTYPE_CTX_TEXT= 69
     
    let GENTYPE_CTX_ANGLERADIUS= 70
     
    let GENTYPE_CTX_DOTVISIBILITY= 71
     
    let GENTYPE_CTX_FILLOPACITY= 72
     
    let GENTYPE_CTX_PLOT= 73
     
    let GENTYPE_CTX_SCALE= 74
     
    let GENTYPE_CTX_INTVAL= 75
     
    let GENTYPE_CTX_POINT1= 76
     
    let GENTYPE_CTX_POINT2= 77
     
    let GENTYPE_CTX_LABELSTICKY= 78
     
    let GENTYPE_CTX_TYPE_I= 79
     
    let GENTYPE_CTX_HASINNERPOINTS= 80
     
    let GENTYPE_CTX_SNAPWIDTH= 81
    // 
    //let GENTYPE_CTX_SNAPTOGRID= 82