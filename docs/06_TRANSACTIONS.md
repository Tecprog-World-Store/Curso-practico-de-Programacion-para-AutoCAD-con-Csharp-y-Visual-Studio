# Transactions

Una `Transaction` controla la apertura y escritura de DBObjects.

Patrón:
```csharp
using Transaction tr = db.TransactionManager.StartTransaction();
var obj = tr.GetObject(id, OpenMode.ForRead);
tr.Commit();
```

Para modificar un objeto, ábralo `ForWrite` o use `UpgradeOpen()` cuando corresponda.
