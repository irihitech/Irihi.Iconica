using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Immutable;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public partial class IconParkPage : UserControl
{
    public IconParkPage()
    {
        InitializeComponent();
        WeakReferenceMessenger.Default.Register<IconParkPage, ColorResourceChangeMessage, string>(this,
            MessengerChannels.IconPark, OnColorResourceChanged);
        WeakReferenceMessenger.Default.Register<IconParkPage, SizeResourceChangeMessage, string>(this,
            MessengerChannels.IconPark, OnSizeResourceChanged);
        WeakReferenceMessenger.Default.Register<IconParkPage, StrokeWidthResourceChangeMessage, string>(this,
            MessengerChannels.IconPark, OnStrokeWidthChanged);
        WeakReferenceMessenger.Default.Register<IconParkPage, ModeResourceChangeMessage, string>(this,
            MessengerChannels.IconPark, OnModeChanged);
    }

    private void OnModeChanged(IconParkPage recipient, ModeResourceChangeMessage message)
    {
        Resources["IconMode"] = message.Value;
    }

    private void OnStrokeWidthChanged(IconParkPage recipient, StrokeWidthResourceChangeMessage message)
    {
        Resources["IconStrokeWidth"] = message.Value;
    }

    private void OnSizeResourceChanged(IconParkPage recipient, SizeResourceChangeMessage message)
    {
        Resources["IconSize"] = message.Value;
    }

    private void OnColorResourceChanged(IconParkPage recipient, ColorResourceChangeMessage message)
    {
        // The application can publish a theme change before the page inherits it.
        if (message.Value is not null &&
            Application.Current?.ActualThemeVariant is { } theme &&
            Resources.ThemeDictionaries.TryGetValue(theme, out var resources) &&
            resources is ResourceDictionary rd)
        {
            rd[message.ResourceKey] = new ImmutableSolidColorBrush(message.Value.Value);
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (DataContext is IconParkPageViewModel vm)
        {
            Resources["IconMode"] = vm.SettingPanel.SelectedMode;
            Resources["IconSize"] = vm.SettingPanel.Size;
            Resources["IconStrokeWidth"] = vm.SettingPanel.StrokeWidth;
        }
        // 触发设置面板按当前主题重发颜色，校正本页资源。
        WeakReferenceMessenger.Default.Send(ActualThemeVariant);
    }
}
