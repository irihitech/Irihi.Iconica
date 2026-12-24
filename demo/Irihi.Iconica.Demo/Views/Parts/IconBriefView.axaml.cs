using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Irihi.Iconica.Demo.ViewModels;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.Views;

public partial class IconBriefView : UserControl
{
    public IconBriefView()
    {
        InitializeComponent();
    }

    private void OnTilePressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is IconInfo icon && this.FindAncestorOfType<IconViewer>()?.DataContext is IconViewerViewModel viewer)
        {
            viewer.Select(icon);
            viewer.TogglePicked(icon);
        }
    }
}
