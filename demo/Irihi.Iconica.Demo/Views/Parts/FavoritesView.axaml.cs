using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Threading;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public sealed partial class FavoritesView : UserControl
{
    private const double CompactBelow = 236;

    public static readonly FuncValueConverter<double, bool> IsCompact = new(width => width < CompactBelow);

    [GeneratedDirectProperty] public partial double GalleryWidth { get; private set; }
    [GeneratedStyledProperty] public partial bool ListMode { get; set; }

    // Same debounce as the gallery: resizing recomputes the columns only once
    // the window stops moving, so the cards do not reflow on every frame.
    private readonly DispatcherTimer _resizeDebounceTimer = new()
    {
        Interval = TimeSpan.FromMilliseconds(50),
    };

    private double _availableWidth;

    public FavoritesView()
    {
        InitializeComponent();
        _resizeDebounceTimer.Tick += (_, _) =>
        {
            _resizeDebounceTimer.Stop();
            UpdateGalleryWidth();
        };
        FavoritesCard.SizeChanged += OnCardSizeChanged;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ListModeProperty) _resizeDebounceTimer.Start();
    }

    private void OnCardSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        _availableWidth = e.NewSize.Width - 24;
        _resizeDebounceTimer.Stop();
        _resizeDebounceTimer.Start();
    }

    // Snap to whole cells so the cards stay centred with equal side margins.
    private void UpdateGalleryWidth()
    {
        var cell = ListMode ? 224 : 108;
        var columns = Math.Clamp((int)(_availableWidth / cell), 1, ListMode ? 6 : 12);
        GalleryWidth = columns * cell;
    }

    private void OnCardPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Control { DataContext: FavoriteItem item } &&
            DataContext is MainWindowViewModel vm && e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
            vm.ActiveFavorite = item;
    }
}

public sealed class FavoriteGlyph : Decorator
{
    public static readonly StyledProperty<bool> UseConfiguredSizeProperty =
        AvaloniaProperty.Register<FavoriteGlyph, bool>(nameof(UseConfiguredSize));

    public bool UseConfiguredSize
    {
        get => GetValue(UseConfiguredSizeProperty);
        set => SetValue(UseConfiguredSizeProperty, value);
    }

    public static readonly StyledProperty<FavoritePreview?> PreviewProperty =
        AvaloniaProperty.Register<FavoriteGlyph, FavoritePreview?>(nameof(Preview));

    public FavoritePreview? Preview
    {
        get => GetValue(PreviewProperty);
        set => SetValue(PreviewProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != PreviewProperty) return;
        if (Preview is not { } preview)
        {
            Child = null;
            return;
        }
        if (change.OldValue is not FavoritePreview old || old.Icon != preview.Icon)
            Child = preview.Icon.Creator?.Invoke();
        if (Child != null)
            IconRenderer.Apply(UseConfiguredSize ? preview.Configuration : preview.Configuration with { Size = 24 }, Child);
    }
}
