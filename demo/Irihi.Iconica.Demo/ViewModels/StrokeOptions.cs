using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Irihi.Iconica.Demo.ViewModels;

public partial class StrokeOptions : ObservableObject
{
    [ObservableProperty] public partial PenLineCap Cap { get; set; } = PenLineCap.Round;
    [ObservableProperty] public partial PenLineJoin Join { get; set; } = PenLineJoin.Round;

    public void Reset()
    {
        Cap = PenLineCap.Round;
        Join = PenLineJoin.Round;
    }
}
