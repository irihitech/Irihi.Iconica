using System;
using System.IO;
using System.Xml.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Skia;
using Avalonia.Skia.Helpers;
using Irihi.Iconica.Demo.ViewModels;
using SkiaSharp;

namespace Irihi.Iconica.Demo;

internal static class IconRenderer
{
    public static async Task<string> RenderAsync(IconConfiguration config, Control icon)
    {
        Apply(config, icon);
        var size = new Size(config.Size, config.Size);
        icon.Measure(size);
        icon.Arrange(new Rect(size));
        using var stream = new MemoryStream();
        using (var canvas = SKSvgCanvas.Create(SKRect.Create((float)size.Width, (float)size.Height), stream))
            await DrawingContextHelper.RenderAsync(canvas, icon, new Rect(size), SkiaPlatform.DefaultDpi);
        stream.Position = 0;
        var svg = XElement.Load(stream);
        svg.SetAttributeValue("viewBox", FormattableString.Invariant($"0 0 {size.Width} {size.Height}"));
        return svg.ToString();
    }

    public static void Apply(IconConfiguration config, Control icon)
    {
        icon.Width = icon.Height = config.Size;
        IBrush BrushFor(string property) => new SolidColorBrush(Color.Parse(config.Colors[property]));
        switch (icon)
        {
            case Lucide.LucideIconBase lucide:
                lucide.Stroke = BrushFor(nameof(lucide.Stroke));
                lucide.StrokeWidth = config.StrokeWidth!.Value;
                lucide.LineCap = Enum.Parse<PenLineCap>(config.LineCap!);
                lucide.LineJoin = Enum.Parse<PenLineJoin>(config.LineJoin!);
                break;
            case IconPark.IconParkBase park:
                park.OuterStroke = BrushFor(nameof(park.OuterStroke));
                park.OuterFill = BrushFor(nameof(park.OuterFill));
                park.InnerStroke = BrushFor(nameof(park.InnerStroke));
                park.InnerFill = BrushFor(nameof(park.InnerFill));
                park.FallbackBrush = BrushFor(nameof(park.FallbackBrush));
                park.Mode = Enum.Parse<IconPark.IconMode>(config.Mode!);
                park.StrokeWidth = config.StrokeWidth!.Value;
                park.LineCap = Enum.Parse<PenLineCap>(config.LineCap!);
                park.LineJoin = Enum.Parse<PenLineJoin>(config.LineJoin!);
                break;
            case TDesign.TDesignIconBase td:
                td.Stroke1 = BrushFor(nameof(td.Stroke1));
                if (config.Mode != null)
                {
                    td.Mode = Enum.Parse<TDesign.IconMode>(config.Mode);
                    td.Stroke2 = BrushFor(nameof(td.Stroke2));
                    td.Fill1 = BrushFor(nameof(td.Fill1));
                    td.Fill2 = BrushFor(nameof(td.Fill2));
                    td.StrokeWidth = config.StrokeWidth!.Value;
                    td.LineCap = Enum.Parse<PenLineCap>(config.LineCap!);
                    td.LineJoin = Enum.Parse<PenLineJoin>(config.LineJoin!);
                }
                break;
            case Semi.SemiIconBase semi:
                semi.Primary = BrushFor(nameof(semi.Primary));
                semi.Secondary = BrushFor(nameof(semi.Secondary));
                break;
            case Semi.Lab.SemiLabIconBase:
                break;
            default:
                throw new NotSupportedException(config.Library);
        }
    }
}
