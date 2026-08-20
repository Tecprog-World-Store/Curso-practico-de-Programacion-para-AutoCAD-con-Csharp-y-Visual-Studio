var layers = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
if (!layers.Has("TW_PIPE"))
{
    layers.UpgradeOpen();
    var layer = new LayerTableRecord { Name = "TW_PIPE" };
    layers.Add(layer);
    tr.AddNewlyCreatedDBObject(layer, true);
}
