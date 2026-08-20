try
{
    // operación CAD
}
catch (Autodesk.AutoCAD.Runtime.Exception ex)
{
    ed.WriteMessage($"\nError AutoCAD: {ex.Message}");
}
catch (System.Exception ex)
{
    ed.WriteMessage($"\nError general: {ex.Message}");
}
