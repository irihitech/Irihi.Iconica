using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Threading;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public partial class IconViewer : UserControl
{
    private readonly DispatcherTimer _resizeDebounceTimer = new()
    {
        Interval = TimeSpan.FromMilliseconds(50),
    };

    public IconViewer()
    {
        InitializeComponent();
        NavAnchor.AddHandler(SelectingItemsControl.IsSelectedChangedEvent,
            OnCategorySelected, handledEventsToo: true);
        IconsContainer.SizeChanged += OnContainerSizeChanged;
        _resizeDebounceTimer.Tick += (_, _) =>
        {
            _resizeDebounceTimer.Stop();
            UpdateColumns();
            Dispatcher.UIThread.Post(() => NavAnchor?.InvalidatePositions());
        };
    }

    // Cells keep a fixed size; extra columns only appear while they fit, up to
    // a cap, and the remaining space is split evenly on both sides.
    private void UpdateColumns()
    {
        var width = IconsContainer.Viewport.Width is > 0 and var viewport ? viewport : IconsContainer.Bounds.Width;
        ColumnCount = Math.Clamp((int)((width - 24) / CellWidth), 1, ListMode ? 6 : 12);
        GalleryWidth = ColumnCount * CellWidth;
    }

    private void OnCategorySelected(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not Ursa.Controls.AnchorItem { IsSelected: true } item) return;
        if (item.TranslatePoint(default, CategoryScroller) is not { } point) return;
        var bottom = point.Y + item.Bounds.Height;
        var delta = point.Y < 4 ? point.Y - 4 : Math.Max(0, bottom + 4 - CategoryScroller.Viewport.Height);
        if (delta != 0) CategoryScroller.Offset += new Vector(0, delta);
    }

    private void OnContainerSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        _resizeDebounceTimer.Stop();
        _resizeDebounceTimer.Start();
    }

    public static readonly StyledProperty<int> ColumnCountProperty = AvaloniaProperty.Register<IconViewer, int>(
        nameof(ColumnCount), defaultValue: 1);

    public int ColumnCount
    {
        get => GetValue(ColumnCountProperty);
        set => SetValue(ColumnCountProperty, value);
    }

    public static readonly StyledProperty<double> GalleryWidthProperty = AvaloniaProperty.Register<IconViewer, double>(
        nameof(GalleryWidth), defaultValue: 108);

    public double GalleryWidth
    {
        get => GetValue(GalleryWidthProperty);
        private set => SetValue(GalleryWidthProperty, value);
    }

    private double CellWidth => ListMode ? 224 : 108;

    public static readonly StyledProperty<bool> ListModeProperty =
        AvaloniaProperty.Register<IconViewer, bool>(nameof(ListMode));

    public bool ListMode
    {
        get => GetValue(ListModeProperty);
        set => SetValue(ListModeProperty, value);
    }

    public static readonly StyledProperty<double> CellHeightProperty =
        AvaloniaProperty.Register<IconViewer, double>(nameof(CellHeight), 96);

    public double CellHeight
    {
        get => GetValue(CellHeightProperty);
        private set => SetValue(CellHeightProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ListModeProperty)
        {
            CellHeight = ListMode ? 80 : 96;
            _resizeDebounceTimer.Start();
        }
        if (change.Property == DataContextProperty)
        {
            if (change.OldValue is IconViewerViewModel old) old.PropertyChanged -= OnViewerChanged;
            if (change.NewValue is IconViewerViewModel current) current.PropertyChanged += OnViewerChanged;
        }
    }

    private void OnCopy(object? sender, RoutedEventArgs e) => this.FindAncestorOfType<MainView>()?.CopyIcon();

    private void OnCopyName(object? sender, RoutedEventArgs e) => this.FindAncestorOfType<MainView>()?.CopyIcon(true);

    private void OnViewerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IconViewerViewModel.Groups)) return;
        IconsContainer.ScrollToHome();
        CategoryScroller.ScrollToHome();
        Dispatcher.UIThread.Post(() => NavAnchor.InvalidatePositions());
    }
}
