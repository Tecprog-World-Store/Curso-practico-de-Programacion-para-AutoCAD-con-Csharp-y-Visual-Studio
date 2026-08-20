using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;

namespace TW.AutoCAD.FluidTools;

internal static class CadLayerService
{
    public static ObjectId Ensure(Database db, Transaction tr, string name, short color)
    {
        var table = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
        if (table.Has(name)) return table[name];

        table.UpgradeOpen();
        var record = new LayerTableRecord
        {
            Name = name,
            Color = Color.FromColorIndex(ColorMethod.ByAci, color)
        };
        ObjectId id = table.Add(record);
        tr.AddNewlyCreatedDBObject(record, true);
        return id;
    }

    public static void EnsureStandardLayers(Database db, Transaction tr)
    {
        Ensure(db, tr, "TW_PIPE", 5);
        Ensure(db, tr, "TW_NODE", 3);
        Ensure(db, tr, "TW_VALVE", 1);
        Ensure(db, tr, "TW_TEXT", 2);
        Ensure(db, tr, "TW_DIM", 8);
    }
}
