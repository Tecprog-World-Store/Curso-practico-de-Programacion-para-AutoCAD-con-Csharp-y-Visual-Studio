using System.Globalization;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace TW.AutoCAD.Mod03;

public sealed class Commands
{
    private const string ValveBlock = "TW_VALVE_BLOCK";

    [CommandMethod("TWMAKEVALVEBLOCK")]
    public void MakeValveBlock()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);

        if (bt.Has(ValveBlock))
        {
            ed.WriteMessage("\nEl bloque ya existe.");
            return;
        }

        bt.UpgradeOpen();

        var btr = new BlockTableRecord { Name = ValveBlock };
        ObjectId btrId = bt.Add(btr);
        tr.AddNewlyCreatedDBObject(btr, true);

        var circle = new Circle(Point3d.Origin, Vector3d.ZAxis, 1.0);
        btr.AppendEntity(circle);
        tr.AddNewlyCreatedDBObject(circle, true);

        var l1 = new Line(new Point3d(-1.5, 0, 0), new Point3d(1.5, 0, 0));
        btr.AppendEntity(l1);
        tr.AddNewlyCreatedDBObject(l1, true);

        var tag = new AttributeDefinition
        {
            Position = new Point3d(0, 1.4, 0),
            Height = 0.35,
            Tag = "TAG",
            Prompt = "Identificador de válvula",
            TextString = "V-001",
            Verifiable = true
        };
        btr.AppendEntity(tag);
        tr.AddNewlyCreatedDBObject(tag, true);

        var diameter = new AttributeDefinition
        {
            Position = new Point3d(0, -1.4, 0),
            Height = 0.30,
            Tag = "DN",
            Prompt = "Diámetro nominal",
            TextString = "DN100",
            Verifiable = true
        };
        btr.AppendEntity(diameter);
        tr.AddNewlyCreatedDBObject(diameter, true);

        tr.Commit();
        ed.WriteMessage("\nBloque de válvula creado.");
    }

    [CommandMethod("TWINSERTVALVE")]
    public void InsertValve()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        var point = ed.GetPoint("\nPunto de inserción: ");
        if (point.Status != PromptStatus.OK) return;

        var tagResult = ed.GetString(new PromptStringOptions("\nTAG: ")
        {
            DefaultValue = "V-001",
            UseDefaultValue = true
        });
        if (tagResult.Status != PromptStatus.OK) return;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        if (!bt.Has(ValveBlock))
        {
            ed.WriteMessage("\nPrimero ejecute TWMAKEVALVEBLOCK.");
            return;
        }

        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

        var reference = new BlockReference(point.Value, bt[ValveBlock]);
        ms.AppendEntity(reference);
        tr.AddNewlyCreatedDBObject(reference, true);

        var definition = (BlockTableRecord)tr.GetObject(bt[ValveBlock], OpenMode.ForRead);
        foreach (ObjectId id in definition)
        {
            if (tr.GetObject(id, OpenMode.ForRead) is not AttributeDefinition ad || ad.Constant)
                continue;

            var ar = new AttributeReference();
            ar.SetAttributeFromBlock(ad, reference.BlockTransform);
            if (ad.Tag.Equals("TAG", StringComparison.OrdinalIgnoreCase))
                ar.TextString = tagResult.StringResult;

            reference.AttributeCollection.AppendAttribute(ar);
            tr.AddNewlyCreatedDBObject(ar, true);
        }

        tr.Commit();
    }

    [CommandMethod("TWLISTBLOCKS")]
    public void ListBlocks()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);

        ed.WriteMessage("\n--- BLOQUES DEFINIDOS ---");
        foreach (ObjectId id in bt)
        {
            var btr = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
            if (!btr.IsAnonymous && !btr.IsLayout)
                ed.WriteMessage($"\n{btr.Name}");
        }
        tr.Commit();
    }

    [CommandMethod("TWEXPORTBLOCKS")]
    public void ExportBlocks()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        var save = ed.GetFileNameForSave(new PromptSaveFileOptions(
            "\nGuardar reporte CSV: ")
        {
            Filter = "CSV (*.csv)|*.csv",
            DialogCaption = "Exportar bloques"
        });
        if (save.Status != PromptStatus.OK) return;

        using var writer = new StreamWriter(
            save.StringResult, false, new UTF8Encoding(true));
        writer.WriteLine("handle,nombre,x,y,z,atributos");

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

        foreach (ObjectId id in ms)
        {
            if (tr.GetObject(id, OpenMode.ForRead) is not BlockReference br)
                continue;

            var def = (BlockTableRecord)tr.GetObject(
                br.DynamicBlockTableRecord, OpenMode.ForRead);

            var attrs = new List<string>();
            foreach (ObjectId aid in br.AttributeCollection)
            {
                if (tr.GetObject(aid, OpenMode.ForRead) is AttributeReference ar)
                    attrs.Add($"{ar.Tag}={ar.TextString}");
            }

            writer.WriteLine(string.Join(",",
                br.Handle,
                Quote(def.Name),
                br.Position.X.ToString(CultureInfo.InvariantCulture),
                br.Position.Y.ToString(CultureInfo.InvariantCulture),
                br.Position.Z.ToString(CultureInfo.InvariantCulture),
                Quote(string.Join("|", attrs))));
        }

        tr.Commit();
        ed.WriteMessage($"\nReporte generado: {save.StringResult}");
    }

    private static string Quote(string text)
        => "\"" + text.Replace("\"", "\"\"") + "\"";
}
