var circle = new Circle(
    new Point3d(0,0,0),
    Vector3d.ZAxis,
    10.0);
modelSpace.AppendEntity(circle);
tr.AddNewlyCreatedDBObject(circle, true);
