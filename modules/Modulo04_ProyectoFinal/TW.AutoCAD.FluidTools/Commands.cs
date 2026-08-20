using System.Globalization;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using TW.AutoCAD.Core;

namespace TW.AutoCAD.FluidTools;

public sealed class Commands
{
    [CommandMethod("TWFTHELP")]
    public void Help()
    {
        Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;
        ed.WriteMessage(
            "\n--- TW AutoCAD FluidTools ---" +
            "\nTWDRAWPIPENET     : dibuja un tramo y almacena datos hidráulicos." +
            "\nTWPIPELABEL       : etiqueta un tramo." +
            "\nTWPIPEHYDRAULICS  : calcula hidráulica de una tubería seleccionada." +
            "\nTWEXPORTPIPECSV   : exporta tramos con XData." +
            "\nTWPROJECTREPORT   : resumen del dibujo." +
            "\nTWVALIDATEDRAWING : valida capas y entidades."
        );
    }

    [CommandMethod("TWDRAWPIPENET")]
    public void DrawPipe()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var p1 = ed.GetPoint("\nNodo inicial: ");
        if (p1.Status != PromptStatus.OK) return;

        var p2 = ed.GetPoint(new PromptPointOptions("\nNodo final: ")
        {
            BasePoint = p1.Value,
            UseBasePoint = true
        });
        if (p2.Status != PromptStatus.OK) return;

        var d = AskPositiveDouble(ed, "\nDiámetro interno [m] <0.10>: ", 0.10);
        if (d is null) return;

        var q = AskNonNegativeDouble(ed, "\nCaudal [m3/s] <0.01>: ", 0.01);
        if (q is null) return;

        var eps = AskNonNegativeDouble(ed, "\nRugosidad absoluta [m] <0.000045>: ", 0.000045);
        if (eps is null) return;

        using Transaction tr = db.TransactionManager.StartTransaction();
        CadLayerService.EnsureStandardLayers(db, tr);
        PipeMetadata.EnsureRegApp(db, tr);

        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

        var line = new Line(p1.Value, p2.Value)
        {
            Layer = "TW_PIPE"
        };
        PipeMetadata.Set(line, d.Value, q.Value, eps.Value);
        ms.AppendEntity(line);
        tr.AddNewlyCreatedDBObject(line, true);

        foreach (Point3d p in new[] { p1.Value, p2.Value })
        {
            var node = new Circle(p, Vector3d.ZAxis, Math.Max(d.Value, 0.05))
            {
                Layer = "TW_NODE"
            };
            ms.AppendEntity(node);
            tr.AddNewlyCreatedDBObject(node, true);
        }

        tr.Commit();

        ed.WriteMessage(
            $"\nTramo creado: L={line.Length:F3} unidades de dibujo; " +
            $"D={d.Value:F4} m; Q={q.Value:F6} m3/s.");
    }

    [CommandMethod("TWPIPEHYDRAULICS")]
    public void PipeHydraulics()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var opt = new PromptEntityOptions("\nSeleccione una línea TW_PIPE: ");
        opt.AddAllowedClass(typeof(Line), exactMatch: false);
        var pick = ed.GetEntity(opt);
        if (pick.Status != PromptStatus.OK) return;

        var nu = AskPositiveDouble(
            ed,
            "\nViscosidad cinemática [m2/s] <1.004e-6>: ",
            1.004e-6);
        if (nu is null) return;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var line = (Line)tr.GetObject(pick.ObjectId, OpenMode.ForRead);

        if (!PipeMetadata.TryGet(line, out double d, out double q, out double eps))
        {
            ed.WriteMessage(
                "\nLa entidad no contiene datos TW_FLUIDTOOLS. " +
                "Créela con TWDRAWPIPENET.");
            return;
        }

        // Se asume para esta práctica que 1 unidad de dibujo = 1 m.
        // En un proyecto real se debe controlar INSUNITS y la escala.
        double lengthM = line.Length;
        PipeHydraulicResult h = Hydraulics.EvaluatePipe(
            lengthM, d, q, eps, nu.Value);

        ed.WriteMessage("\n--- RESULTADO HIDRÁULICO ---");
        ed.WriteMessage($"\nL = {h.LengthM:F3} m");
        ed.WriteMessage($"\nD = {h.DiameterM:F4} m");
        ed.WriteMessage($"\nQ = {h.FlowM3s:F6} m3/s");
        ed.WriteMessage($"\nV = {h.VelocityMs:F4} m/s");
        ed.WriteMessage($"\nRe = {h.Reynolds:E3}");
        ed.WriteMessage($"\nf = {h.FrictionFactor:F6}");
        ed.WriteMessage($"\nhf = {h.HeadLossM:F4} m");

        tr.Commit();
    }

    [CommandMethod("TWPIPELABEL")]
    public void PipeLabel()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var opt = new PromptEntityOptions("\nSeleccione tubería: ");
        opt.AddAllowedClass(typeof(Line), false);
        var pick = ed.GetEntity(opt);
        if (pick.Status != PromptStatus.OK) return;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var line = (Line)tr.GetObject(pick.ObjectId, OpenMode.ForRead);
        if (!PipeMetadata.TryGet(line, out double d, out double q, out _))
        {
            ed.WriteMessage("\nNo contiene metadatos TW.");
            return;
        }

        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
        CadLayerService.EnsureStandardLayers(db, tr);

        Point3d mid = new(
            (line.StartPoint.X + line.EndPoint.X) / 2.0,
            (line.StartPoint.Y + line.EndPoint.Y) / 2.0,
            0);

        var text = new DBText
        {
            Position = mid,
            Height = Math.Max(line.Length * 0.02, 0.2),
            TextString = $"D={d:F3} m  Q={q:F4} m3/s",
            Layer = "TW_TEXT"
        };
        ms.AppendEntity(text);
        tr.AddNewlyCreatedDBObject(text, true);
        tr.Commit();
    }

    [CommandMethod("TWEXPORTPIPECSV")]
    public void ExportPipeCsv()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var save = ed.GetFileNameForSave(new PromptSaveFileOptions(
            "\nGuardar CSV de tuberías: ")
        {
            Filter = "CSV (*.csv)|*.csv"
        });
        if (save.Status != PromptStatus.OK) return;

        using var writer = new StreamWriter(
            save.StringResult, false, new UTF8Encoding(true));
        writer.WriteLine("handle,layer,length_drawing_units,diameter_m,flow_m3s,roughness_m");

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

        foreach (ObjectId id in ms)
        {
            if (tr.GetObject(id, OpenMode.ForRead) is not Line line)
                continue;
            if (!PipeMetadata.TryGet(line, out double d, out double q, out double eps))
                continue;

            writer.WriteLine(string.Join(",",
                line.Handle,
                line.Layer,
                line.Length.ToString(CultureInfo.InvariantCulture),
                d.ToString(CultureInfo.InvariantCulture),
                q.ToString(CultureInfo.InvariantCulture),
                eps.ToString(CultureInfo.InvariantCulture)));
        }

        tr.Commit();
        ed.WriteMessage($"\nCSV exportado: {save.StringResult}");
    }

    [CommandMethod("TWPROJECTREPORT")]
    public void ProjectReport()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        int total = 0;
        int pipes = 0;
        double totalLength = 0;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

        foreach (ObjectId id in ms)
        {
            total++;
            if (tr.GetObject(id, OpenMode.ForRead) is Line line &&
                PipeMetadata.TryGet(line, out _, out _, out _))
            {
                pipes++;
                totalLength += line.Length;
            }
        }

        tr.Commit();

        ed.WriteMessage("\n--- TW PROJECT REPORT ---");
        ed.WriteMessage($"\nArchivo: {Path.GetFileName(doc.Name)}");
        ed.WriteMessage($"\nObjetos Model Space: {total}");
        ed.WriteMessage($"\nTuberías TW: {pipes}");
        ed.WriteMessage($"\nLongitud total TW: {totalLength:F3} unidades de dibujo");
    }

    [CommandMethod("TWVALIDATEDRAWING")]
    public void ValidateDrawing()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var layers = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);

        ed.WriteMessage("\n--- VALIDACIÓN CAD ---");
        foreach (string required in CadConventions.RequiredLayers)
        {
            ed.WriteMessage(
                layers.Has(required)
                    ? $"\n[OK] {required}"
                    : $"\n[FALTA] {required}");
        }

        tr.Commit();
    }

    private static double? AskPositiveDouble(Editor ed, string message, double defaultValue)
    {
        var opt = new PromptDoubleOptions(message)
        {
            AllowNegative = false,
            AllowZero = false,
            DefaultValue = defaultValue,
            UseDefaultValue = true
        };
        var r = ed.GetDouble(opt);
        return r.Status == PromptStatus.OK ? r.Value : null;
    }

    private static double? AskNonNegativeDouble(Editor ed, string message, double defaultValue)
    {
        var opt = new PromptDoubleOptions(message)
        {
            AllowNegative = false,
            AllowZero = true,
            DefaultValue = defaultValue,
            UseDefaultValue = true
        };
        var r = ed.GetDouble(opt);
        return r.Status == PromptStatus.OK ? r.Value : null;
    }
}
