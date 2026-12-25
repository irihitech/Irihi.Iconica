using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;
using Irihi.Iconica.Demo.Localization;
using Irihi.Iconica.Demo.Models;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public partial class IconDetailView : UserControl
{
    public IconDetailView()
    {
        InitializeComponent();
    }

    private void OnTagTapped(object? sender, TappedEventArgs e) => ShowTagActions(sender);

    private void OnTagPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Label label && e.GetCurrentPoint(label).Properties.IsRightButtonPressed)
        {
            ShowTagActions(label);
            e.Handled = true;
        }
    }

    private void OnTagKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key is not (Key.Enter or Key.Space)) return;
        ShowTagActions(sender);
        e.Handled = true;
    }

    private void ShowTagActions(object? sender)
    {
        if (sender is not Label { DataContext: IconTag tag } label ||
            DataContext is not IIconDetail { IconInfo: { } icon } detail) return;

        var flyout = new MenuFlyout();
        var search = new MenuItem { Header = Languages.Text("SearchTag") };
        search.Click += (_, _) => WeakReferenceMessenger.Default.Send(new IconTagRequestedMessage(detail.Library, icon, tag));
        flyout.Items.Add(search);
        flyout.ShowAt(label);
    }
}
