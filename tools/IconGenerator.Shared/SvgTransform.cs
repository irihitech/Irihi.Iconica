using System.Globalization;
using System.Text.RegularExpressions;

namespace IconGenerator.Shared;

public static class SvgTransform
{
    private static readonly Regex Syntax = new(@"^\s*(matrix|rotate)\s*\(([^()]*)\)\s*$", RegexOptions.CultureInvariant);

    public static string? ToCode(string? transform, bool compact = false)
    {
        if (string.IsNullOrWhiteSpace(transform)) return null;
        var match = Syntax.Match(transform);
        if (!match.Success) throw new InvalidDataException($"Unsupported SVG transform: {transform}");
        var parts = Regex.Split(match.Groups[2].Value.Trim(), @"\s*,\s*|\s+");
        var values = parts.Select(p =>
            double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && double.IsFinite(v)
                ? v : throw new InvalidDataException($"Invalid SVG transform: {transform}")).ToArray();
        string Format(double value) => value.ToString(compact ? "0.########" : "R", CultureInfo.InvariantCulture);
        if (match.Groups[1].Value == "matrix")
        {
            if (values.Length != 6) throw new InvalidDataException($"Invalid SVG matrix: {transform}");
            return $"new Matrix({string.Join(", ", compact ? values.Select(Format) : parts)})";
        }
        if (values.Length != 1 && values.Length != 3)
            throw new InvalidDataException($"Invalid SVG rotation: {transform}");
        var radians = values[0] * (Math.PI / 180);
        if (values.Length == 1) return $"Matrix.CreateRotation({Format(radians)})";
        var cos = Math.Cos(radians);
        var sin = Math.Sin(radians);
        var x = values[1];
        var y = values[2];
        return $"new Matrix({Format(cos)}, {Format(sin)}, {Format(-sin)}, {Format(cos)}, " +
               $"{Format(x * (1 - cos) + y * sin)}, {Format(y * (1 - cos) - x * sin)})";
    }
}
