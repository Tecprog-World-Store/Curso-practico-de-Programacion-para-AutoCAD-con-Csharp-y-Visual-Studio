var line = new Line(
    new Point3d(0, 0, 0),
    new Point3d(100, 0, 0));

modelSpace.AppendEntity(line);
tr.AddNewlyCreatedDBObject(line, true);
