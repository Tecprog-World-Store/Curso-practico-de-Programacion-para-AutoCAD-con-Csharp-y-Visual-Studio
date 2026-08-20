using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace TW.AutoCAD.Mod01;

/// <summary>
/// Módulo 1. Comandos introductorios.
/// Todos los comandos comienzan con TW para reducir colisiones con otros plugins.
/// </summary>
public sealed class Commands
{
    [CommandMethod("TWHELLO")]
    public void Hello()
    {
        Document doc = Application.DocumentManager.MdiActiveDocument;
        Editor ed = doc.Editor;

        ed.WriteMessage("\n[TW Educa] Hola desde C# y AutoCAD .NET API.");
        ed.WriteMessage($"\nDibujo actual: {Path.GetFileName(doc.Name)}");
        ed.WriteMessage($"\nBase de datos: {doc.Database.Filename}");
    }

    [CommandMethod("TWINFO")]
    public void Info()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        ed.WriteMessage("\n--- TWINFO ---");
        ed.WriteMessage($"\nArchivo: {doc.Name}");
        ed.WriteMessage($"\nINSUNITS: {db.Insunits}");
        ed.WriteMessage($"\nLIMMIN: {db.Limmin}");
        ed.WriteMessage($"\nLIMMAX: {db.Limmax}");
        ed.WriteMessage($"\nExtmin: {db.Extmin}");
        ed.WriteMessage($"\nExtmax: {db.Extmax}");
    }

    [CommandMethod("TWSELECTINFO")]
    public void SelectInfo()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var options = new PromptEntityOptions(
            "\nSeleccione una entidad para inspeccionarla: ");
        PromptEntityResult result = ed.GetEntity(options);

        if (result.Status != PromptStatus.OK)
        {
            ed.WriteMessage("\nOperación cancelada.");
            return;
        }

        using Transaction tr = db.TransactionManager.StartTransaction();
        var entity = (Entity)tr.GetObject(result.ObjectId, OpenMode.ForRead);

        ed.WriteMessage("\n--- ENTIDAD ---");
        ed.WriteMessage($"\nTipo DXF: {entity.GetRXClass().DxfName}");
        ed.WriteMessage($"\nCapa: {entity.Layer}");
        ed.WriteMessage($"\nColor index: {entity.ColorIndex}");
        ed.WriteMessage($"\nLinetype: {entity.Linetype}");
        ed.WriteMessage($"\nHandle: {entity.Handle}");

        if (entity.GeometricExtents is Extents3d ext)
        {
            ed.WriteMessage($"\nExtensión min: {ext.MinPoint}");
            ed.WriteMessage($"\nExtensión max: {ext.MaxPoint}");
        }

        tr.Commit();
    }

    [CommandMethod("TWCOUNT")]
    public void CountEntities()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        int count = 0;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var model = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

        foreach (ObjectId id in model)
        {
            if (!id.IsErased)
                count++;
        }

        tr.Commit();
        ed.WriteMessage($"\nModel Space contiene {count} objeto(s).");
    }

    [CommandMethod("TWDWGINFO")]
    public void DrawingInfo()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        ed.WriteMessage("\n--- INFORMACIÓN DEL DIBUJO ---");
        ed.WriteMessage($"\nNombre: {Path.GetFileName(doc.Name)}");
        ed.WriteMessage($"\nRuta: {doc.Name}");
        ed.WriteMessage($"\nUnidades: {db.Insunits}");
        ed.WriteMessage($"\nTileMode: {db.TileMode}");
        ed.WriteMessage($"\nAnnoAllVisible: {db.AnnoAllVisible}");
    }
}
