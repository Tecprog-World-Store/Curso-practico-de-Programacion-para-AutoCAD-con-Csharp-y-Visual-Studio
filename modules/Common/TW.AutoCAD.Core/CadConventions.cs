namespace TW.AutoCAD.Core;

public static class CadConventions
{
    public static readonly string[] RequiredLayers =
    {
        "TW_PIPE",
        "TW_NODE",
        "TW_VALVE",
        "TW_TEXT",
        "TW_DIM"
    };

    public static string NormalizeLayerName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nombre de capa vacío.", nameof(name));

        var normalized = name.Trim().ToUpperInvariant().Replace(' ', '_');
        foreach (var ch in normalized)
        {
            if (!(char.IsLetterOrDigit(ch) || ch == '_' || ch == '-'))
                throw new ArgumentException($"Carácter no permitido en capa: {ch}");
        }
        return normalized;
    }
}
