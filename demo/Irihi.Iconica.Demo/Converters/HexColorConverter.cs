using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Irihi.Avalonia.Shared.Converters;

namespace Irihi.Iconica.Demo.Converters;

public sealed class HexColorConverter : MarkupValueConverter
{
    public override object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Color c ? (c.A == 255 ? $"#{c.R:X2}{c.G:X2}{c.B:X2}" : $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}") : null;

    public override object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var text = value?.ToString()?.Trim() ?? "";
        if (!text.StartsWith('#')) text = "#" + text;
        return Color.TryParse(text, out var color) ? color : BindingOperations.DoNothing;
    }
}
