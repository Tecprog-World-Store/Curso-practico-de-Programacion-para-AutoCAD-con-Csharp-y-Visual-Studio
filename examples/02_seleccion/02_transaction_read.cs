using Transaction tr = db.TransactionManager.StartTransaction();
var ent = (Entity)tr.GetObject(objectId, OpenMode.ForRead);
ed.WriteMessage($"\nCapa: {ent.Layer}");
tr.Commit();
