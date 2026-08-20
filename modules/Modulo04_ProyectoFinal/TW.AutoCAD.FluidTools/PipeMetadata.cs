using Autodesk.AutoCAD.DatabaseServices;

namespace TW.AutoCAD.FluidTools;

/// <summary>
/// Ejemplo sencillo de datos extendidos XData.
/// Registra diámetro [m], caudal [m3/s] y rugosidad [m] en una entidad.
/// </summary>
internal static class PipeMetadata
{
    public const string AppName = "TW_FLUIDTOOLS";

    public static void EnsureRegApp(Database db, Transaction tr)
    {
        var table = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead);
        if (table.Has(AppName)) return;

        table.UpgradeOpen();
        var rec = new RegAppTableRecord { Name = AppName };
        table.Add(rec);
        tr.AddNewlyCreatedDBObject(rec, true);
    }

    public static void Set(Entity entity, double diameterM, double flowM3s, double roughnessM)
    {
        entity.XData = new ResultBuffer(
            new TypedValue((int)DxfCode.ExtendedDataRegAppName, AppName),
            new TypedValue((int)DxfCode.ExtendedDataReal, diameterM),
            new TypedValue((int)DxfCode.ExtendedDataReal, flowM3s),
            new TypedValue((int)DxfCode.ExtendedDataReal, roughnessM)
        );
    }

    public static bool TryGet(Entity entity, out double d, out double q, out double eps)
    {
        d = q = eps = 0;
        ResultBuffer? rb = entity.GetXDataForApplication(AppName);
        if (rb is null) return false;

        TypedValue[] values = rb.AsArray();
        if (values.Length < 4) return false;

        d = Convert.ToDouble(values[1].Value);
        q = Convert.ToDouble(values[2].Value);
        eps = Convert.ToDouble(values[3].Value);
        return true;
    }
}
