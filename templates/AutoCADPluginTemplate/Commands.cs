using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace TW.AutoCAD.Template;

public sealed class Commands
{
    [CommandMethod("TWTEMPLATE")]
    public void Run()
    {
        Document doc = Application.DocumentManager.MdiActiveDocument;
        Editor ed = doc.Editor;
        ed.WriteMessage("\nPlugin de plantilla funcionando.");
    }
}
