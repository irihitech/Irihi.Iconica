using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Immutable;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;
using Irihi.Iconica.Demo.Models;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public partial class TDesignPage : UserControl
{
    public TDesignPage()
    {
        InitializeComponent();
        WeakReferenceMessenger.Default.Register<TDesignPage, ColorResourceChangeMessage, string>(this,
            MessengerChannels.TDesign, OnColorResourceChanged);
        WeakReferenceMessenger.Default.Register<TDesignPage, SizeResourceChangeMessage, string>(this,
            MessengerChannels.TDesign, OnSizeResourceChanged);
        WeakReferenceMessenger.Default.Register<TDesignPage, StrokeWidthResourceChangeMessage, string>(this,
            MessengerChannels.TDesign, OnStrokeWidthChanged);
        WeakReferenceMessenger.Default.Register<TDesignPage, TDesignModeResourceChangeMessage, string>(this,
            MessengerChannels.TDesign, OnModeChanged);
        WeakReferenceMessenger.Default.Register<TDesignPage, TDesignVariantResourceChangeMessage, string>(this,
            MessengerChannels.TDesign, OnVariantChanged);
    }

    private void OnVariantChanged(TDesignPage recipient, TDesignVariantResourceChangeMessage message)
    {
        if (DataContext is TDesignPageViewModel vm)
        {
            vm.Viewer.Filter = message.Value == IconVariant.Filled ? IconInfo.IsFilled : IconInfo.IsOutline;
        }
    }

    private void OnModeChanged(TDesignPage recipient, TDesignModeResourceChangeMessage message)
    {
        Resources["TDesignMode"] = message.Value;
    }

    private void OnStrokeWidthChanged(TDesignPage recipient, StrokeWidthResourceChangeMessage message)
    {
        Resources["IconStrokeWidth"] = message.Value;
    }

    private void OnSizeResourceChanged(TDesignPage recipient, SizeResourceChangeMessage message)
    {
        Resources["IconSize"] = message.Value;
    }

    private void OnColorResourceChanged(TDesignPage recipient, ColorResourceChangeMessage message)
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
