using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Immutable;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;

namespace Irihi.Iconica.Demo.Views;

public partial class SemiPage : UserControl
{
    public SemiPage()
    {
        InitializeComponent();
        WeakReferenceMessenger.Default.Register<SemiPage, ColorResourceChangeMessage, string>(this,
            MessengerChannels.Semi, OnColorResourceChanged);
        WeakReferenceMessenger.Default.Register<SemiPage, SizeResourceChangeMessage, string>(this,
            MessengerChannels.Semi, OnSizeResourceChanged);
    }

    private void OnSizeResourceChanged(SemiPage recipient, SizeResourceChangeMessage message)
    {
        Resources["IconSize"] = message.Value;
    }

    private void OnColorResourceChanged(SemiPage recipient, ColorResourceChangeMessage message)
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
        // 触发设置面板按当前主题重发颜色，校正本页资源。
        WeakReferenceMessenger.Default.Send(ActualThemeVariant);
    }
}
