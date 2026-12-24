using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public partial class IconDetailViewModel : ObservableObject
{
    [ObservableProperty] public partial IconInfo? IconInfo { get; set; }

    partial void OnIconInfoChanged(IconInfo? oldValue, IconInfo? newValue)
    {
        if (ReferenceEquals(oldValue, newValue)) return;
        if (oldValue != null) oldValue.IsSelected = false;
        if (newValue != null) newValue.IsSelected = true;
    }
}
