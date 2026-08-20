using System.Globalization;

namespace TW.AutoCAD.Core;

/// <summary>
/// Funciones didácticas de hidráulica separadas de AutoCAD.
/// Esta separación permite probar la lógica científica sin abrir AutoCAD.
/// </summary>
public static class Hydraulics
{
    public const double Gravity = 9.80665;

    /// <summary>Área interna de una tubería circular [m²].</summary>
    public static double PipeArea(double diameterM)
    {
        RequirePositive(diameterM, nameof(diameterM));
        return Math.PI * diameterM * diameterM / 4.0;
    }

    /// <summary>Velocidad media V=Q/A [m/s].</summary>
    public static double Velocity(double flowM3s, double diameterM)
    {
        if (flowM3s < 0) throw new ArgumentOutOfRangeException(nameof(flowM3s));
        return flowM3s / PipeArea(diameterM);
    }

    /// <summary>Número de Reynolds Re=V D / nu.</summary>
    public static double Reynolds(double velocityMs, double diameterM, double kinematicViscosityM2s)
    {
        if (velocityMs < 0) throw new ArgumentOutOfRangeException(nameof(velocityMs));
        RequirePositive(diameterM, nameof(diameterM));
        RequirePositive(kinematicViscosityM2s, nameof(kinematicViscosityM2s));
        return velocityMs * diameterM / kinematicViscosityM2s;
    }

    /// <summary>
    /// Factor de fricción de Darcy. Para régimen laminar usa 64/Re.
    /// Para turbulento usa la aproximación explícita de Swamee-Jain.
    /// </summary>
    public static double DarcyFrictionFactor(double reynolds, double roughnessM, double diameterM)
    {
        RequirePositive(reynolds, nameof(reynolds));
        if (roughnessM < 0) throw new ArgumentOutOfRangeException(nameof(roughnessM));
        RequirePositive(diameterM, nameof(diameterM));

        if (reynolds < 2300.0)
            return 64.0 / reynolds;

        var relativeRoughness = roughnessM / diameterM;
        var term = relativeRoughness / 3.7 + 5.74 / Math.Pow(reynolds, 0.9);
        return 0.25 / Math.Pow(Math.Log10(term), 2);
    }

    /// <summary>Pérdida de carga Darcy-Weisbach [m].</summary>
    public static double DarcyWeisbachHeadLoss(
        double frictionFactor,
        double lengthM,
        double diameterM,
        double velocityMs)
    {
        RequirePositive(frictionFactor, nameof(frictionFactor));
        if (lengthM < 0) throw new ArgumentOutOfRangeException(nameof(lengthM));
        RequirePositive(diameterM, nameof(diameterM));
        if (velocityMs < 0) throw new ArgumentOutOfRangeException(nameof(velocityMs));

        return frictionFactor * (lengthM / diameterM) *
               (velocityMs * velocityMs / (2.0 * Gravity));
    }

    public static PipeHydraulicResult EvaluatePipe(
        double lengthM,
        double diameterM,
        double flowM3s,
        double roughnessM,
        double kinematicViscosityM2s)
    {
        var velocity = Velocity(flowM3s, diameterM);
        var re = Reynolds(velocity, diameterM, kinematicViscosityM2s);
        var f = DarcyFrictionFactor(re, roughnessM, diameterM);
        var hf = DarcyWeisbachHeadLoss(f, lengthM, diameterM, velocity);
        return new PipeHydraulicResult(lengthM, diameterM, flowM3s, velocity, re, f, hf);
    }

    private static void RequirePositive(double value, string name)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(name, "Debe ser > 0.");
    }
}

public sealed record PipeHydraulicResult(
    double LengthM,
    double DiameterM,
    double FlowM3s,
    double VelocityMs,
    double Reynolds,
    double FrictionFactor,
    double HeadLossM)
{
    public string ToCsv()
    {
        var c = CultureInfo.InvariantCulture;
        return string.Join(",",
            LengthM.ToString(c),
            DiameterM.ToString(c),
            FlowM3s.ToString(c),
            VelocityMs.ToString(c),
            Reynolds.ToString(c),
            FrictionFactor.ToString(c),
            HeadLossM.ToString(c));
    }
}
