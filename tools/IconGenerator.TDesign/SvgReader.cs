using System.Globalization;
using System.Xml;
using IconGenerator.Shared;

namespace IconGenerator.TDesign;

public static class SvgReader
{
    public static void WalkElements(XmlElement parent, string? inheritedLayer, List<DrawingElement> result,
        string? inheritedFill = null, string? inheritedStroke = null,
        bool hidden = false, bool zeroStroke = false)
    {
        var parentFill = Paint(parent, "fill", inheritedFill);
        var parentStroke = Paint(parent, "stroke", inheritedStroke);
        hidden |= IsZero(parent, "opacity") || parent.GetAttribute("display") == "none";
        zeroStroke = parent.HasAttribute("stroke-width") ? IsZero(parent, "stroke-width") : zeroStroke;
        foreach (var node in parent.ChildNodes)
        {
            if (node is not XmlElement element) continue;

            var layer = inheritedLayer;
            if (element.Name == "g")
            {
                if (element.HasAttribute("transform"))
                    throw new InvalidDataException("Unsupported SVG group transform.");
                var id = element.GetAttribute("id");
                if (IsLayerId(id)) layer = id;
                WalkElements(element, layer, result, parentFill, parentStroke, hidden, zeroStroke);
                continue;
            }

            if (element.Name is "title" or "desc" or "metadata") continue;
            if (element.Name is not ("path" or "ellipse" or "rect" or "circle" or "line"))
                throw new InvalidDataException($"Unsupported SVG element: {element.Name}");
            if (element.ChildNodes.OfType<XmlElement>().Any())
                throw new InvalidDataException($"Unsupported children in SVG element: {element.Name}");

            var selfId = element.GetAttribute("id");
            var effectiveLayer = IsLayerId(selfId) ? selfId : layer;

            var fill = Paint(element, "fill", parentFill);
            var stroke = Paint(element, "stroke", parentStroke);
            var fillIndex = -1;
            var strokeIndex = -1;
            if (fill == "none") fillIndex = -1;
            else if (TryGetLayerNumber(effectiveLayer, "fill", out var fillN)) fillIndex = fillN + 1;
            else if (fill != "none") fillIndex = 0;
            if (stroke == "none" || (element.HasAttribute("stroke-width") ? IsZero(element, "stroke-width") : zeroStroke)) strokeIndex = -1;
            else if (TryGetLayerNumber(effectiveLayer, "stroke", out var strokeN)) strokeIndex = strokeN - 1;
            else if (!string.IsNullOrEmpty(stroke)) strokeIndex = 0;

            if (hidden || IsZero(element, "opacity") || element.GetAttribute("display") == "none")
                fillIndex = strokeIndex = -1;

            var transform = element.GetAttribute("transform");
            var matrix = SvgTransform.ToCode(transform, compact: true);

            switch (element.Name)
            {
                case "path":
                {
                    var d = element.GetAttribute("d");
                    SvgPath.Validate(d);
                    result.Add(new PathDrawingElement
                    {
                        Data = d,
                        FillIndex = fillIndex,
                        StrokeIndex = strokeIndex,
                        Transform = matrix,
                    });
                    break;
                }
                case "circle":
                case "ellipse":
                {
                    var cx = ParseDouble(element.GetAttribute("cx"));
                    var cy = ParseDouble(element.GetAttribute("cy"));
                    var r = ParseDouble(element.GetAttribute("r"));
                    var rx = r ?? ParseDouble(element.GetAttribute("rx")) ?? 0;
                    var ry = r ?? ParseDouble(element.GetAttribute("ry")) ?? 0;
                    result.Add(new EllipseDrawingElement
                    {
                        X = cx ?? 0,
                        Y = cy ?? 0,
                        RadiusX = rx,
                        RadiusY = ry,
                        FillIndex = fillIndex,
                        StrokeIndex = strokeIndex,
                        Transform = matrix,
                    });
                    break;
                }
                case "rect":
                {
                    result.Add(new RectDrawingElement
                    {
                        X = ParseDouble(element.GetAttribute("x")) ?? 0,
                        Y = ParseDouble(element.GetAttribute("y")) ?? 0,
                        Width = ParseDouble(element.GetAttribute("width")) ?? 0,
                        Height = ParseDouble(element.GetAttribute("height")) ?? 0,
                        Rx = ParseDouble(element.GetAttribute("rx")),
                        Ry = ParseDouble(element.GetAttribute("ry")),
                        FillIndex = fillIndex,
                        StrokeIndex = strokeIndex,
                        Transform = matrix,
                    });
                    break;
                }
                case "line":
                {
                    result.Add(new LineDrawingElement
                    {
                        X1 = ParseDouble(element.GetAttribute("x1")) ?? 0,
                        Y1 = ParseDouble(element.GetAttribute("y1")) ?? 0,
                        X2 = ParseDouble(element.GetAttribute("x2")) ?? 0,
                        Y2 = ParseDouble(element.GetAttribute("y2")) ?? 0,
                        FillIndex = fillIndex,
                        StrokeIndex = strokeIndex,
                        Transform = matrix,
                    });
                    break;
                }
            }
        }
    }

    public static bool CanDraw(DrawingElement element)
    {
        var fill = element.FillIndex >= 0;
        var stroke = element.StrokeIndex >= 0;
        if (!fill && !stroke) return false;
        return element switch
        {
            LineDrawingElement line => stroke && (line.X1 != line.X2 || line.Y1 != line.Y2),
            RectDrawingElement rect => rect.Width > 0 && rect.Height > 0,
            EllipseDrawingElement ellipse => ellipse.RadiusX > 0 && ellipse.RadiusY > 0,
            PathDrawingElement path => path.Data is { Length: > 0 },
            _ => false
        };
    }

    static string? Paint(XmlElement element, string name, string? inherited)
    {
        if (!element.HasAttribute(name)) return inherited;
        var value = element.GetAttribute(name).Trim();
        if (value == "inherit") return inherited;
        if (value == "transparent") return "none";
        if (value.Length == 0 || value.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Unsupported SVG {name}: {value}");
        return value;
    }

    static bool IsZero(XmlElement element, string name)
        => element.HasAttribute(name) &&
           double.TryParse(element.GetAttribute(name), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
           value <= 0;

    static bool IsLayerId(string id) => id.StartsWith("fill") || id.StartsWith("stroke");

    static bool TryGetLayerNumber(string? layerId, string prefix, out int number)
    {
        number = 0;
        if (string.IsNullOrEmpty(layerId) || !layerId.StartsWith(prefix, StringComparison.Ordinal)) return false;
        return int.TryParse(layerId.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out number);
    }

    static double? ParseDouble(string value)
        => value.Length > 0 ? double.Parse(value, CultureInfo.InvariantCulture) : null;
}
