using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;

namespace TW.AutoCAD.Mod02;

internal static class LayerTools
{
    public static ObjectId EnsureLayer(
        Database db,
        Transaction tr,
        string layerName,
        short aciColor)
    {
        var table = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);

        if (table.Has(layerName))
            return table[layerName];

        table.UpgradeOpen();

        var record = new LayerTableRecord
        {
            Name = layerName,
            Color = Color.FromColorIndex(ColorMethod.ByAci, aciColor)
        };

        ObjectId id = table.Add(record);
        tr.AddNewlyCreatedDBObject(record, true);
        return id;
    }
}
