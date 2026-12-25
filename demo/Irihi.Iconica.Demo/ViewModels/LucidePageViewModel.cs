using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public class LucidePageViewModel
{
    public IconViewerViewModel Viewer { get; }
    public IconDetailViewModel Detail { get; } = new("Lucide");
    public LucideSettingPanelViewModel SettingPanel { get; } = new();

    public LucidePageViewModel()
    {
        Viewer = new IconViewerViewModel(IconInfo.LucideIconInfos, Detail);
    }
}
