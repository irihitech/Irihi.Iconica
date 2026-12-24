using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public interface IIconDetail
{
    IconInfo? IconInfo { get; }
    string Library { get; }
    object? Glyph { get; }
}

public partial class IconDetailViewModel(string library) : ObservableObject, IIconDetail
{
    public string Library { get; } = library;
    public object? Glyph => IconInfo;

    [NotifyPropertyChangedFor(nameof(Glyph))]
    [ObservableProperty] public partial IconInfo? IconInfo { get; set; }

    partial void OnIconInfoChanged(IconInfo? oldValue, IconInfo? newValue)
    {
        if (ReferenceEquals(oldValue, newValue)) return;
        if (oldValue != null) oldValue.IsSelected = false;
        if (newValue != null) newValue.IsSelected = true;
    }
}
