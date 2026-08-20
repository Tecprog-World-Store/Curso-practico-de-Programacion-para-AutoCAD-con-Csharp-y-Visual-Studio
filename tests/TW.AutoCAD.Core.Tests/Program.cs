using TW.AutoCAD.Core;

int passed = 0;
int failed = 0;

void Test(string name, Action action)
{
    try
    {
        action();
        Console.WriteLine($"PASS {name}");
        passed++;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"FAIL {name}: {ex.Message}");
        failed++;
    }
}

void Near(double actual, double expected, double tolerance)
{
    if (Math.Abs(actual - expected) > tolerance)
        throw new Exception($"actual={actual}, expected={expected}, tol={tolerance}");
}

Test("PipeArea D=0.1", () =>
{
    Near(Hydraulics.PipeArea(0.1), Math.PI * 0.01 / 4.0, 1e-12);
});

Test("Velocity", () =>
{
    var v = Hydraulics.Velocity(0.01, 0.1);
    Near(v, 0.01 / (Math.PI * 0.01 / 4.0), 1e-12);
});

Test("Laminar friction", () =>
{
    Near(Hydraulics.DarcyFrictionFactor(1000, 0, 0.1), 0.064, 1e-12);
});

Test("Turbulent friction positive", () =>
{
    var f = Hydraulics.DarcyFrictionFactor(100000, 0.000045, 0.1);
    if (!(f > 0 && f < 0.1))
        throw new Exception($"f inesperado: {f}");
});

Test("Head loss", () =>
{
    var hf = Hydraulics.DarcyWeisbachHeadLoss(0.02, 100, 0.1, 2.0);
    if (hf <= 0) throw new Exception("hf debe ser > 0");
});

Test("Layer normalization", () =>
{
    if (CadConventions.NormalizeLayerName(" tw pipe ") != "TW_PIPE")
        throw new Exception("Normalización incorrecta");
});

Console.WriteLine($"\nResumen: {passed} passed, {failed} failed");
return failed == 0 ? 0 : 1;
