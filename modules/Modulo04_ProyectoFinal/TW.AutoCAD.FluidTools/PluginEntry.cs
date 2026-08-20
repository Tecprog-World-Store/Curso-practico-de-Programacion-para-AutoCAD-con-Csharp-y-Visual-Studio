using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;

namespace TW.AutoCAD.FluidTools;

public sealed class PluginEntry : IExtensionApplication
{
    public void Initialize()
    {
        Document? doc = Application.DocumentManager.MdiActiveDocument;
        doc?.Editor.WriteMessage(
            "\n[TW FluidTools] Plugin cargado. Ejecute TWFTHELP para ver comandos.");
    }

    public void Terminate()
    {
        // No hay recursos persistentes que liberar en esta versión educativa.
    }
}
