using System;
using System.Globalization;
using Irihi.Avalonia.Shared.Converters;

namespace Irihi.Iconica.Demo.Converters;

public sealed class ModeLabelConverter : MarkupValueConverter
{
    public override object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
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
}
