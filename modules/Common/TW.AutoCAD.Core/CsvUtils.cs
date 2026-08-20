using System.Globalization;
using System.Text;

namespace TW.AutoCAD.Core;

public static class CsvUtils
{
    public static void WriteLines(string path, IEnumerable<string[]> rows)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        foreach (var row in rows)
            writer.WriteLine(string.Join(",", row.Select(Escape)));
    }

    public static string Escape(string value)
    {
        value ??= string.Empty;
        if (value.Contains('"'))
            value = value.Replace("\"", "\"\"");
        return value.IndexOfAny([',', '"', '\n', '\r']) >= 0
            ? $"\"{value}\""
            : value;
    }

    public static double ParseDoubleInvariant(string text)
        => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
}
