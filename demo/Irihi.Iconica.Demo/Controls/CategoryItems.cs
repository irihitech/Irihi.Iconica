using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.Controls;

// Reserve the full category height for anchor navigation, but only give the
// virtualizing grid a source when the category approaches the viewport.
public sealed partial class CategoryItems : ItemsControl
{
    [GeneratedStyledProperty] public partial IReadOnlyList<IconInfo>? Icons { get; set; }
    [GeneratedStyledProperty(DefaultValue = 1)] public partial int Columns { get; set; }
    [GeneratedStyledProperty(DefaultValue = 96d)] public partial double CellHeight { get; set; }

    private bool _active;

    protected override Type StyleKeyOverride => typeof(ItemsControl);

    static CategoryItems()
    {
        AffectsMeasure<CategoryItems>(IconsProperty, ColumnsProperty, CellHeightProperty);
    }

    public CategoryItems()
    {
        EffectiveViewportChanged += (_, e) =>
        {
            var viewport = e.EffectiveViewport;
            var active = viewport.Height > 0 && viewport.Bottom >= -CellHeight &&
                         viewport.Top <= Bounds.Height + CellHeight;
            if (active == _active) return;
            _active = active;
            ItemsSource = active ? Icons : null;
        };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IconsProperty && _active)
            ItemsSource = Icons;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        var rows = Math.Ceiling((Icons?.Count ?? 0) / (double)Math.Max(1, Columns));
        return new Size(size.Width, rows * CellHeight);
    }
}
