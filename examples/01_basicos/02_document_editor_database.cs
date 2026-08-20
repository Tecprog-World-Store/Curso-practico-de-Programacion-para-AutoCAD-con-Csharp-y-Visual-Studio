var doc = Autodesk.AutoCAD.ApplicationServices.Application
    .DocumentManager.MdiActiveDocument;

var ed = doc.Editor;       // interacción con usuario / consola
var db = doc.Database;     // datos del DWG

ed.WriteMessage($"\nArchivo: {doc.Name}");
ed.WriteMessage($"\nUnidades: {db.Insunits}");
