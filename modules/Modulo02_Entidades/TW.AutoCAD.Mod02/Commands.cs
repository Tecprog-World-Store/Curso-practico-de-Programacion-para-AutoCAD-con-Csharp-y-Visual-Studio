using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace TW.AutoCAD.Mod02;

public sealed class Commands
{
    [CommandMethod("TWLINE")]
    public void DrawLine()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var p1 = ed.GetPoint("\nPunto inicial: ");
        if (p1.Status != PromptStatus.OK) return;

        var p2Options = new PromptPointOptions("\nPunto final: ")
        {
            BasePoint = p1.Value,
            UseBasePoint = true
        };
        var p2 = ed.GetPoint(p2Options);
        if (p2.Status != PromptStatus.OK) return;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

        var line = new Line(p1.Value, p2.Value)
        {
            LayerId = LayerTools.EnsureLayer(db, tr, "TW_PIPE", 5)
        };

        ms.AppendEntity(line);
        tr.AddNewlyCreatedDBObject(line, true);
        tr.Commit();

        ed.WriteMessage($"\nLínea creada. Longitud = {line.Length:F3} unidades.");
    }

    [CommandMethod("TWCIRCLE")]
    public void DrawCircle()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var center = ed.GetPoint("\nCentro: ");
        if (center.Status != PromptStatus.OK) return;

        var radiusOptions = new PromptDistanceOptions("\nRadio: ")
        {
            BasePoint = center.Value,
            UseBasePoint = true,
            AllowNegative = false,
            AllowZero = false
        };
        var radius = ed.GetDistance(radiusOptions);
        if (radius.Status != PromptStatus.OK) return;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

        var circle = new Circle(
            center.Value, Vector3d.ZAxis, radius.Value)
        {
            LayerId = LayerTools.EnsureLayer(db, tr, "TW_NODE", 3)
        };

        ms.AppendEntity(circle);
        tr.AddNewlyCreatedDBObject(circle, true);
        tr.Commit();
    }

    [CommandMethod("TWRECT")]
    public void Rectangle()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var p1 = ed.GetPoint("\nPrimera esquina: ");
        if (p1.Status != PromptStatus.OK) return;

        var p2 = ed.GetCorner("\nEsquina opuesta: ", p1.Value);
        if (p2.Status != PromptStatus.OK) return;

        double x1 = Math.Min(p1.Value.X, p2.Value.X);
        double x2 = Math.Max(p1.Value.X, p2.Value.X);
        double y1 = Math.Min(p1.Value.Y, p2.Value.Y);
        double y2 = Math.Max(p1.Value.Y, p2.Value.Y);

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

        var pl = new Polyline(4);
        pl.AddVertexAt(0, new Point2d(x1, y1), 0, 0, 0);
        pl.AddVertexAt(1, new Point2d(x2, y1), 0, 0, 0);
        pl.AddVertexAt(2, new Point2d(x2, y2), 0, 0, 0);
        pl.AddVertexAt(3, new Point2d(x1, y2), 0, 0, 0);
        pl.Closed = true;
        pl.LayerId = LayerTools.EnsureLayer(db, tr, "TW_DIM", 8);

        ms.AppendEntity(pl);
        tr.AddNewlyCreatedDBObject(pl, true);
        tr.Commit();

        ed.WriteMessage($"\nÁrea = {pl.Area:F3} unidades².");
    }

    [CommandMethod("TWPIPE2D")]
    public void DrawPipe2D()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var p1 = ed.GetPoint("\nInicio del eje de tubería: ");
        if (p1.Status != PromptStatus.OK) return;

        var p2 = ed.GetPoint(new PromptPointOptions("\nFinal del eje: ")
        {
            BasePoint = p1.Value,
            UseBasePoint = true
        });
        if (p2.Status != PromptStatus.OK) return;

        var diameter = ed.GetDouble(new PromptDoubleOptions(
            "\nDiámetro gráfico de la tubería: ")
        {
            AllowNegative = false,
            AllowZero = false,
            DefaultValue = 0.5,
            UseDefaultValue = true
        });
        if (diameter.Status != PromptStatus.OK) return;

        Vector3d axis = p2.Value - p1.Value;
        if (axis.Length < 1e-9)
        {
            ed.WriteMessage("\nLos puntos no pueden coincidir.");
            return;
        }

        Vector3d normal2D = new Vector3d(-axis.Y, axis.X, 0).GetNormal();
        Vector3d offset = normal2D * (diameter.Value / 2.0);

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
        ObjectId layer = LayerTools.EnsureLayer(db, tr, "TW_PIPE", 5);

        foreach (var (a, b) in new[]
        {
            (p1.Value + offset, p2.Value + offset),
            (p1.Value - offset, p2.Value - offset),
            (p1.Value, p2.Value)
        })
        {
            var line = new Line(a, b) { LayerId = layer };
            ms.AppendEntity(line);
            tr.AddNewlyCreatedDBObject(line, true);
        }

        tr.Commit();
        ed.WriteMessage($"\nTubería 2D creada. Longitud eje = {axis.Length:F3}.");
    }

    [CommandMethod("TWLAYER")]
    public void CreateTeachingLayers()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var db = doc.Database;
        var ed = doc.Editor;

        using Transaction tr = db.TransactionManager.StartTransaction();

        LayerTools.EnsureLayer(db, tr, "TW_PIPE", 5);
        LayerTools.EnsureLayer(db, tr, "TW_NODE", 3);
        LayerTools.EnsureLayer(db, tr, "TW_VALVE", 1);
        LayerTools.EnsureLayer(db, tr, "TW_TEXT", 2);
        LayerTools.EnsureLayer(db, tr, "TW_DIM", 8);

        tr.Commit();
        ed.WriteMessage("\nCapas TW creadas/verificadas.");
    }

    [CommandMethod("TWTEXT")]
    public void InsertText()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        var ed = doc.Editor;
        var db = doc.Database;

        var point = ed.GetPoint("\nPunto de inserción: ");
        if (point.Status != PromptStatus.OK) return;

        var text = ed.GetString(new PromptStringOptions("\nTexto: ")
        {
            AllowSpaces = true
        });
        if (text.Status != PromptStatus.OK) return;

        using Transaction tr = db.TransactionManager.StartTransaction();
        var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
        var ms = (BlockTableRecord)tr.GetObject(
            bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

        var dbText = new DBText
        {
            Position = point.Value,
            Height = 2.5,
            TextString = text.StringResult,
            LayerId = LayerTools.EnsureLayer(db, tr, "TW_TEXT", 2)
        };

        ms.AppendEntity(dbText);
        tr.AddNewlyCreatedDBObject(dbText, true);
        tr.Commit();
    }
}
