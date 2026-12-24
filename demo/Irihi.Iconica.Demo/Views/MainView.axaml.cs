using System;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia;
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
    public bool IsSemi => Name == "Semi";

    public static LibraryOption[] All { get; } =
        [Load("IconPark", "png"), Load("TDesign", "ico"), new("Semi", null)];

    private static LibraryOption Load(string name, string extension)
    {
        using var stream = AssetLoader.Open(new Uri($"avares://Irihi.Iconica.Demo/Assets/Brands/{name}.{extension}"));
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
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
    }

    internal async void CopyIcon(bool nameOnly = false)
    {
        if (DataContext is not MainWindowViewModel vm || vm.Viewer.Detail.IconInfo is not { } icon) return;
        var text = nameOnly ? icon.ClassName : vm.CreateExport().ClipboardMarkup(ActualThemeVariant == ThemeVariant.Dark);
        if (text != null) await CopyTextAsync(this, Toasts, text, nameOnly ? "已复制类名" : "已复制 XAML");
    }

    internal static async Task CopyTextAsync(Control source, WindowToastManager toasts, string text, string message)
    {
        try
        {
            var clipboard = TopLevel.GetTopLevel(source)?.Clipboard ?? throw new InvalidOperationException();
            await clipboard.SetTextAsync(text);
            toasts.Show(new Toast(message,
                NotificationType.Success, TimeSpan.FromSeconds(1.5), showClose: false));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            toasts.Show(new Toast("复制失败，请检查剪贴板权限", NotificationType.Error));
        }
    }
}
