using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.Views;

// Reserve the full category height for anchor navigation, but only give the
// virtualizing grid a source when the category approaches the viewport.
public sealed class CategoryItems : ItemsControl
{
    public static readonly StyledProperty<IReadOnlyList<IconInfo>?> IconsProperty =
        AvaloniaProperty.Register<CategoryItems, IReadOnlyList<IconInfo>?>(nameof(Icons));
    public static readonly StyledProperty<int> ColumnsProperty =
        AvaloniaProperty.Register<CategoryItems, int>(nameof(Columns), 1);
    public static readonly StyledProperty<double> CellHeightProperty =
        AvaloniaProperty.Register<CategoryItems, double>(nameof(CellHeight), 96);

    private bool _active;

    protected override Type StyleKeyOverride => typeof(ItemsControl);

    public IReadOnlyList<IconInfo>? Icons
    {
        get => GetValue(IconsProperty);
        set => SetValue(IconsProperty, value);
    }

    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    public double CellHeight
    {
        get => GetValue(CellHeightProperty);
        set => SetValue(CellHeightProperty, value);
    }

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
