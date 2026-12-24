using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Data.Converters;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public partial class FavoritesView : UserControl
{
    public static readonly FuncValueConverter<double, bool> IsCompact = new(width => width < 236);

    public FavoritesView() => InitializeComponent();

    private void OnCardPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Control { DataContext: FavoriteItem item } &&
            DataContext is MainWindowViewModel vm && e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
            vm.ActiveFavorite = item;
    }
}

public sealed class FavoriteGlyph : Decorator
{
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
        if (Child != null) IconRenderer.Apply(preview.Configuration, Child);
    }
}
