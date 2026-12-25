using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Controls.Notifications;
using Ursa.Controls;
using Irihi.Iconica.Demo.ViewModels;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Avalonia.Shared.Helpers;

namespace Irihi.Iconica.Demo.Views;

public record LibraryOption(string Name, Bitmap? Logo)
{
    public bool IsFavorites => Name == "收藏";
    public bool HasLogo => Logo != null;
    public bool IsSemi => Name == "Semi";
    public bool IsLucide => Name == "Lucide";

    public static LibraryOption[] All { get; } =
        [Load("IconPark"), Load("TDesign"), new("Semi", null), new("Lucide", null), new("收藏", null)];

    public static readonly FuncValueConverter<string, LibraryOption> ForLibrary =
        new(name => name switch
        {
            "IconPark" => All[0],
            "TDesign" => All[1],
            "Semi" or "Semi.Lab" => All[2],
            "Lucide" => All[3],
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        });

    private static LibraryOption Load(string name)
    {
        using var stream = AssetLoader.Open(new Uri($"avares://Irihi.Iconica.Demo/Assets/Brands/{name}.ico"));
        return new LibraryOption(name, new Bitmap(stream));
    }
}

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
        AddHandler(KeyDownEvent, OnShortcut, RoutingStrategies.Tunnel);
        if (Application.Current is { } app)
        {
            app.GetObservable(Application.ActualThemeVariantProperty).Subscribe(OnActualThemeChanged);
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (Application.Current is { } app)
        {
            WeakReferenceMessenger.Default.Send(app.ActualThemeVariant);
        }
    }

    private static void OnActualThemeChanged(ThemeVariant themeVariant)
    {
        WeakReferenceMessenger.Default.Send(themeVariant);
    }

    private void OnShortcut(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && e.KeyModifiers == KeyModifiers.Control)
        {
            var search = FavoriteSearchBox.IsVisible ? FavoriteSearchBox : SearchBox;
            search.Focus();
            search.SelectAll();
            e.Handled = true;
        }
    }

    private enum CopyFormat { Xaml, ClassName, Svg }

    private void OnCopyXaml(object? sender, RoutedEventArgs e) => CopyIcon(CopyFormat.Xaml);
    private void OnCopyClass(object? sender, RoutedEventArgs e) => CopyIcon(CopyFormat.ClassName);
    private void OnCopySvg(object? sender, RoutedEventArgs e) => CopyIcon(CopyFormat.Svg);

    private async void CopyIcon(CopyFormat format)
    {
        if (DataContext is not MainWindowViewModel vm || vm.CurrentIcon is not { } icon) return;
        try
        {
            if (vm.CurrentConfiguration(ActualThemeVariant == ThemeVariant.Dark) is not { } config) return;
            var (text, label) = format switch
            {
                CopyFormat.Xaml => (config.ToXaml(), "XAML"),
                CopyFormat.ClassName => (config.ClassName, "类名"),
                CopyFormat.Svg => (await IconRenderer.RenderAsync(config, icon.Creator?.Invoke() ?? throw new InvalidOperationException()), "SVG"),
                _ => throw new ArgumentOutOfRangeException(nameof(format))
            };
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard ?? throw new InvalidOperationException();
            await clipboard.SetTextAsync(text);
            Toasts.Show(new Toast($"已复制 {label}",
                NotificationType.Success, TimeSpan.FromSeconds(1.5), showClose: false));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            Toasts.Show(new Toast("复制失败", NotificationType.Error));
        }
    }
}
