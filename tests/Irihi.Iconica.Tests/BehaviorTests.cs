using System.Collections.Immutable;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Skia;
using Avalonia.Skia.Helpers;
using Irihi.Iconica.Core;
using Irihi.Iconica.Demo;
using Irihi.Iconica.Demo.ViewModels;
using SkiaSharp;
using Xunit;

namespace Irihi.Iconica.Tests;

public class BehaviorTests
{
    [AvaloniaFact]
    public async Task DemoExportsAllSemiGradientIcons()
    {
        var config = new IconConfiguration("Semi", "", "semi", 24, null, null, null, null,
            ImmutableDictionary<string, string>.Empty.Add("Primary", "#FF0000").Add("Secondary", "#0000FF"));
        foreach (var type in typeof(Semi.SemiIconBase).Assembly.GetExportedTypes()
                     .Where(t => t.IsSubclassOf(typeof(Semi.SemiIconBase)) && t.Name.EndsWith("Level3", StringComparison.Ordinal)))
        {
            var icon = (Semi.SemiIconBase)Activator.CreateInstance(type)!;
            var svg = await IconRenderer.RenderAsync(config, icon);
            Assert.False(icon.IsInitialized);
            Assert.Contains("<path", svg);
            Assert.Contains("Gradient", svg);
        }
        var regular = await IconRenderer.RenderAsync(config, new Semi.Icons.AIBellLevel2());
        Assert.Contains("<path", regular);
    }

    [AvaloniaFact]
    public async Task MountedIconsTrackInheritedForegroundAndOverrides()
    {
        var icon = new Semi.Icons.AIBellLevel3();
        var parent = new Border { Child = icon };
        parent.SetValue(global::Avalonia.Controls.Documents.TextElement.ForegroundProperty, Brushes.Red);
        var window = new Window { Content = parent };
        window.Show();
        try
        {
            Assert.Equal(Brushes.Red, icon.Primary);
            parent.SetValue(global::Avalonia.Controls.Documents.TextElement.ForegroundProperty, Brushes.Blue);
            Assert.Equal(Brushes.Blue, icon.Primary);
            icon.Gradient = Brushes.Green;
            Assert.DoesNotContain("Gradient", await RenderingTests.Svg(icon));
            icon.ClearValue(Semi.SemiIconBase.GradientProperty);
            Assert.Contains("Gradient", await RenderingTests.Svg(icon));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task RepresentativeSetsRenderAndRespondToModes()
    {
        Control[] icons =
        [
            new IconPark.Icons.Home { OuterStroke = Brushes.Black },
            new TDesign.Icons.Home { Stroke1 = Brushes.Black },
            new Semi.Icons.AIBellLevel2 { Primary = Brushes.Black },
            new Semi.Lab.Accessibility(),
            new Lucide.Icons.Activity { Stroke = Brushes.Black }
        ];
        foreach (var icon in icons)
            Assert.True(await HasPixels(icon), icon.GetType().FullName);
        var td = (TDesign.TDesignIconBase)icons[1];
        td.Mode = TDesign.IconMode.OutlineDouble;
        Assert.True(await HasPixels(td));
        var park = (IconPark.IconParkBase)icons[0];
        park.Mode = IconPark.IconMode.TwoTone;
        Assert.True(await HasPixels(park));
    }

    internal static async Task<bool> HasPixels(Control icon)
    {
        var size = new Size(24, 24);
        icon.Measure(size);
        icon.Arrange(new Rect(size));
        using var surface = SKSurface.Create(new SKImageInfo(24, 24));
        surface.Canvas.Clear(SKColors.Transparent);
        await DrawingContextHelper.RenderAsync(surface.Canvas, icon, new Rect(size), SkiaPlatform.DefaultDpi);
        using var image = surface.Snapshot();
        using var bitmap = SKBitmap.FromImage(image);
        for (var y = 0; y < 24; y++)
            for (var x = 0; x < 24; x++)
                if (bitmap.GetPixel(x, y).Alpha > 0) return true;
        return false;
    }

    [AvaloniaFact]
    public async Task ForegroundAndStrokeChangesAffectRendering()
    {
        var icon = new Semi.Icons.AIBellLevel2 { Primary = Brushes.Red, Secondary = Brushes.Blue };
        var original = await RenderingTests.Svg(icon);
        icon.Primary = Brushes.Green;
        icon.Secondary = Brushes.Yellow;
        var changed = await RenderingTests.Svg(icon);
        Assert.NotEqual(original, changed);
        icon.ClearValue(Semi.SemiIconBase.PrimaryProperty);
        icon.ClearValue(Semi.SemiIconBase.SecondaryProperty);
        Assert.NotEqual(changed, await RenderingTests.Svg(icon));

        var stroke = new Lucide.Icons.Activity { Stroke = Brushes.Red };
        var thin = await RenderingTests.Svg(stroke);
        stroke.StrokeWidth = 5;
        stroke.LineCap = PenLineCap.Square;
        stroke.LineJoin = PenLineJoin.Bevel;
        Assert.NotEqual(thin, await RenderingTests.Svg(stroke));
    }

    [AvaloniaFact]
    public void DefaultBrushesAreImmutable()
    {
        var semi = new Semi.Icons.AIBellLevel3();
        Assert.IsType<global::Avalonia.Media.Immutable.ImmutableLinearGradientBrush>(semi.Gradient);
        Assert.IsType<global::Avalonia.Media.Immutable.ImmutableSolidColorBrush>(semi.Secondary);
        Assert.IsType<global::Avalonia.Media.Immutable.ImmutableSolidColorBrush>(new TDesign.Icons.Home().Fill1);
        Assert.Equal(4, Enum.GetValues<TDesign.IconMode>().Distinct().Count());
    }

    private sealed class FilledPathIcon(string data) : TDesign.TDesignIconBase
    {
        protected override DrawingElement[] DrawingData =>
            [new PathDrawingElement { Data = StreamGeometry.Parse(data), FillIndex = 0 }];
    }

    [AvaloniaFact]
    public async Task SkiaDistinguishesDegenerateAndVisiblePaths()
    {
        var degenerate = new FilledPathIcon("M0 0L1 1Z") { Stroke1 = Brushes.Black };
        var triangle = new FilledPathIcon("M0 0L12 0L0 12Z") { Stroke1 = Brushes.Black };
        Assert.False(await HasPixels(degenerate));
        Assert.True(await HasPixels(triangle));
    }

    private sealed class SquareSemi : Semi.SemiIconBase
    {
        protected override DrawingElement[] DrawingData =>
            [new RectDrawingElement { Width = 24, Height = 24, FillIndex = 1 }];
    }

    private sealed class SquareTDesign : TDesign.TDesignIconBase
    {
        protected override DrawingElement[] DrawingData =>
            [new RectDrawingElement { Width = 24, Height = 24, FillIndex = 0 }];
    }

    [AvaloniaFact]
    public async Task NonSquareBoundsKeepExistingScalingContracts()
    {
        async Task<bool> PixelAt(Control icon, int x, int y)
        {
            var size = new Size(48, 24);
            icon.Width = 48;
            icon.Height = 24;
            icon.Measure(size);
            icon.Arrange(new Rect(size));
            using var surface = SKSurface.Create(new SKImageInfo(48, 24));
            surface.Canvas.Clear(SKColors.Transparent);
            await DrawingContextHelper.RenderAsync(surface.Canvas, icon, new Rect(size), SkiaPlatform.DefaultDpi);
            using var image = surface.Snapshot();
            using var bitmap = SKBitmap.FromImage(image);
            return bitmap.GetPixel(x, y).Alpha > 0;
        }

        Assert.False(await PixelAt(new SquareSemi(), 2, 12));
        Assert.True(await PixelAt(new SquareSemi(), 24, 12));
        Assert.True(await PixelAt(new SquareTDesign { Stroke1 = Brushes.Black }, 2, 12));
        Assert.Equal(TDesign.IconMode.FilledMultiple, Enum.Parse<TDesign.IconMode>("OutlineFilledMultiple"));
    }

    private static DrawingElement[] SlotRectangles(double scale) => Enumerable.Range(0, 4)
        .Select(i => (DrawingElement)new RectDrawingElement
        {
            X = (2 + 6 * i) * scale, Y = 6 * scale, Width = 3 * scale,
            Height = 12 * scale, FillIndex = i
        }).ToArray();

    private sealed class SlotTDesign : TDesign.TDesignIconBase
    {
        protected override DrawingElement[] DrawingData => SlotRectangles(1);
    }

    private sealed class SlotIconPark : IconPark.IconParkBase
    {
        protected override DrawingElement[] DrawingData => SlotRectangles(2);
    }

    private static async Task<SKColor[]> SampleSlots(Control icon)
    {
        var size = new Size(24, 24);
        icon.Measure(size);
        icon.Arrange(new Rect(size));
        using var surface = SKSurface.Create(new SKImageInfo(24, 24));
        surface.Canvas.Clear(SKColors.Transparent);
        await DrawingContextHelper.RenderAsync(surface.Canvas, icon, new Rect(size), SkiaPlatform.DefaultDpi);
        using var image = surface.Snapshot();
        using var bitmap = SKBitmap.FromImage(image);
        return Enumerable.Range(0, 4).Select(i => bitmap.GetPixel(3 + 6 * i, 12)).ToArray();
    }

    [AvaloniaFact]
    public async Task ModeChangesRemapColorsOnTheSameInstance()
    {
        var td = new SlotTDesign
        {
            Stroke1 = Brushes.Red, Stroke2 = Brushes.Blue, Fill1 = Brushes.Green, Fill2 = Brushes.Yellow,
            Mode = TDesign.IconMode.OutlineSingle
        };
        Assert.Equal(new[] { SKColors.Red, SKColors.Red, new SKColor(0, 0, 0, 0), new SKColor(0, 0, 0, 0) }, await SampleSlots(td));
        td.Mode = TDesign.IconMode.OutlineDouble;
        Assert.Equal(new[] { SKColors.Red, SKColors.Blue, new SKColor(0, 0, 0, 0), new SKColor(0, 0, 0, 0) }, await SampleSlots(td));
        td.Mode = TDesign.IconMode.FilledMultiple;
        Assert.Equal(new[] { SKColors.Red, SKColors.Blue, new SKColor(0, 128, 0), SKColors.Yellow }, await SampleSlots(td));

        var park = new SlotIconPark
        {
            OuterStroke = Brushes.Red, OuterFill = Brushes.Blue, InnerStroke = Brushes.Green,
            InnerFill = Brushes.Yellow, Mode = IconPark.IconMode.MultiColor
        };
        Assert.Equal(new[] { SKColors.Red, SKColors.Blue, new SKColor(0, 128, 0), SKColors.Yellow }, await SampleSlots(park));
        park.Mode = IconPark.IconMode.TwoTone;
        Assert.Equal(new[] { SKColors.Red, SKColors.Blue, SKColors.Red, SKColors.Blue }, await SampleSlots(park));
    }

    [Fact]
    public void PenOverridesPreserveOtherSettings()
    {
        var dash = new DashStyle(new double[] { 2, 3 }, 1);
        var pen = new Pen(Brushes.Red, 2, dash, PenLineCap.Round, PenLineJoin.Bevel, 4);
        var element = new PathDrawingElement { StrokeThickness = 5 };
        var resolved = element.ResolvePen(pen)!;
        Assert.Equal(5, resolved.Thickness);
        Assert.Same(dash, resolved.DashStyle);
        Assert.Equal(4, resolved.MiterLimit);
        Assert.Equal(PenLineCap.Round, resolved.LineCap);
        Assert.Equal(PenLineJoin.Bevel, resolved.LineJoin);
    }

    [AvaloniaFact]
    [Trait("Category", "Full")]
    public async Task AllIconsRender()
    {
        Type[] bases = [typeof(IconPark.IconParkBase), typeof(TDesign.TDesignIconBase),
            typeof(Semi.SemiIconBase), typeof(Semi.Lab.SemiLabIconBase), typeof(Lucide.LucideIconBase)];
        var failures = new List<string>();
        foreach (var baseType in bases)
        {
            var types = baseType.Assembly.GetExportedTypes()
                .Where(t => !t.IsAbstract && t.IsSubclassOf(baseType)).ToArray();
            Assert.True(types.Length > 0, $"No icons found for {baseType.FullName}.");
            foreach (var type in types)
            {
                try
                {
                    var icon = (Control)Activator.CreateInstance(type)!;
                    icon.SetValue(global::Avalonia.Controls.Documents.TextElement.ForegroundProperty, Brushes.Black);
                    if (!await HasPixels(icon)) failures.Add($"{type.FullName}: empty");
                }
                catch (Exception e) { failures.Add($"{type.FullName}: {e.Message}"); }
            }
        }
        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }
}
