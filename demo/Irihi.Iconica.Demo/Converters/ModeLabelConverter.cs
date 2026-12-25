using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Irihi.Iconica.Demo.Localization;

namespace Irihi.Iconica.Demo.Converters;

public sealed class ModeLabelConverter : IMultiValueConverter
{
    public static ModeLabelConverter Instance { get; } = new();

    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = values[0] switch
        {
            IconPark.IconMode.Line => "Line",
            IconPark.IconMode.Fill => "Fill",
            IconPark.IconMode.TwoTone => "TwoTone",
            IconPark.IconMode.MultiColor => "MultiColor",
            TDesign.IconMode.OutlineSingle => "OutlineSingle",
            TDesign.IconMode.OutlineDouble => "OutlineDouble",
            TDesign.IconMode.OutlineFilledDouble => "OutlineFilledDouble",
            TDesign.IconMode.OutlineFilledMultiple => "OutlineFilledMultiple",
            _ => null
        };
        return key == null ? values[0]?.ToString() : Languages.Text(key);
    }
}
