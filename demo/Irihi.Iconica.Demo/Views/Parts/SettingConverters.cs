using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace Irihi.Iconica.Demo.Views;

public sealed class HexColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Color c ? (c.A == 255 ? $"#{c.R:X2}{c.G:X2}{c.B:X2}" : $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}") : null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var text = value?.ToString()?.Trim() ?? "";
        if (!text.StartsWith('#')) text = "#" + text;
        return Color.TryParse(text, out var color) ? color : BindingOperations.DoNothing;
    }
}

public sealed class ModeLabelConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        IconPark.IconMode.Line => "线性",
        IconPark.IconMode.Fill => "填充",
        IconPark.IconMode.TwoTone => "双色",
        IconPark.IconMode.MultiColor => "多色",
        TDesign.IconMode.OutlineSingle => "单色描边",
        TDesign.IconMode.OutlineDouble => "双色描边",
        TDesign.IconMode.FilledDouble => "双色填充",
        TDesign.IconMode.FilledMultiple => "多色填充",
        _ => value?.ToString()
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
