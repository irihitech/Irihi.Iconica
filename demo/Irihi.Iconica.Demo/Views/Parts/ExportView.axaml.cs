using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Irihi.Iconica.Demo.ViewModels;

namespace Irihi.Iconica.Demo.Views;

public partial class ExportView : UserControl
{
    public ExportView()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        if (DataContext is ExportViewModel vm)
            CurrentMarkup.Text = vm.ClipboardMarkup(ActualThemeVariant == ThemeVariant.Dark);
    }

    private async void OnCopy(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string text })
            await MainView.CopyTextAsync(this, Toasts, text, "已复制");
    }
}