using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public partial class IconDetailView : UserControl
{
    public IconDetailView()
    {
        InitializeComponent();
    }

    private void OnTogglePicked(object? sender, RoutedEventArgs e)
    {
        if (this.FindAncestorOfType<MainView>()?.DataContext is MainWindowViewModel { Viewer: { Detail.IconInfo: { } icon } } vm)
            vm.Viewer.TogglePicked(icon);
    }

    private void OnCopy(object? sender, RoutedEventArgs e) => this.FindAncestorOfType<MainView>()?.CopyIcon();
    private void OnCopyName(object? sender, RoutedEventArgs e) => this.FindAncestorOfType<MainView>()?.CopyIcon(true);
}
