using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;

public class Demo
{
    [CommandMethod("TWDEMO1")]
    public void Demo1()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        doc.Editor.WriteMessage("\nMi primer comando.");
    }
}
