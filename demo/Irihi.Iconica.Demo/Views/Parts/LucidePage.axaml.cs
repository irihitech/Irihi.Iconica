using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Immutable;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;

namespace Irihi.Iconica.Demo.Views;

public partial class LucidePage : UserControl
{
    public LucidePage()
    {
        InitializeComponent();
        WeakReferenceMessenger.Default.Register<LucidePage, ColorResourceChangeMessage, string>(this,
            MessengerChannels.Lucide, OnColorResourceChanged);
        WeakReferenceMessenger.Default.Register<LucidePage, SizeResourceChangeMessage, string>(this,
            MessengerChannels.Lucide, OnSizeResourceChanged);
        WeakReferenceMessenger.Default.Register<LucidePage, StrokeWidthResourceChangeMessage, string>(this,
            MessengerChannels.Lucide, OnStrokeWidthChanged);
    }

    private void OnStrokeWidthChanged(LucidePage recipient, StrokeWidthResourceChangeMessage message)
    {
        Resources["IconStrokeWidth"] = message.Value;
    }

    private void OnSizeResourceChanged(LucidePage recipient, SizeResourceChangeMessage message)
    {
        Resources["IconSize"] = message.Value;
    }

    private void OnColorResourceChanged(LucidePage recipient, ColorResourceChangeMessage message)
    {
        // The application can publish a theme change before the page inherits it.
        if (message.Value is not null &&
            Application.Current?.ActualThemeVariant is { } theme &&
            Resources.ThemeDictionaries.TryGetValue(theme, out var resources) &&
            resources is ResourceDictionary rd)
        {
            rd["LucideStroke"] = new ImmutableSolidColorBrush(message.Value.Value);
        }
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (DataContext is ViewModels.LucidePageViewModel vm)
        {
            Resources["IconSize"] = vm.SettingPanel.Size;
            Resources["IconStrokeWidth"] = vm.SettingPanel.StrokeWidth;
        }
        WeakReferenceMessenger.Default.Send(ActualThemeVariant);
    }
}
