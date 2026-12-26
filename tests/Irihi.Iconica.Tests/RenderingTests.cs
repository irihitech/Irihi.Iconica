using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Skia;
using Avalonia.Skia.Helpers;
using SkiaSharp;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(Irihi.Iconica.Tests.TestAppBuilder))]

namespace Irihi.Iconica.Tests;

public class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<Application>()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).UseSkia();
}

public class RenderingTests
{
    internal static async Task<string> Svg(Control icon)
    {
        var size = new Size(24, 24);
        icon.Measure(size);
        icon.Arrange(new Rect(size));
        using var stream = new MemoryStream();
        using (var canvas = SKSvgCanvas.Create(SKRect.Create(24, 24), stream))
            await DrawingContextHelper.RenderAsync(canvas, icon, new Rect(size), SkiaPlatform.DefaultDpi);
        return System.Text.Encoding.UTF8.GetString(stream.ToArray());
    }

    [AvaloniaFact]
    public async Task SemiGradientRendersWithoutInitialization()
    {
        var icon = new Semi.Icons.AIBellLevel3 { Primary = Brushes.Red, Secondary = Brushes.Blue };
        var svg = await Svg(icon);
        Assert.False(icon.IsInitialized);
        Assert.Contains("<path", svg);
        Assert.Contains("Gradient", svg);
        icon.Gradient = Brushes.Green;
        var custom = await Svg(icon);
        Assert.Contains("<path", custom);
        Assert.DoesNotContain("Gradient", custom);
        icon.ClearValue(Semi.SemiIconBase.GradientProperty);
        Assert.Contains("Gradient", await Svg(icon));
    }
}
