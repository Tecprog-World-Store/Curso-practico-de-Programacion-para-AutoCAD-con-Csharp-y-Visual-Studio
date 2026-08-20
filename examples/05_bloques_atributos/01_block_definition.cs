var btr = new BlockTableRecord { Name = "TW_EQUIPO" };
ObjectId blockId = blockTable.Add(btr);
tr.AddNewlyCreatedDBObject(btr, true);
