using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public class SemiPageViewModel
{
    public IconViewerViewModel Viewer { get; }
    public IconDetailViewModel Detail { get; }
    public SemiSettingPanelViewModel SettingPanel { get; }

    public SemiPageViewModel()
    {
        Detail = new IconDetailViewModel("Semi");
        Viewer = new IconViewerViewModel(IconInfo.SemiIconInfos, Detail,
            new("SemiFill", IconInfo.IsSemiFill),
            new("SemiStroke", IconInfo.IsSemiStroked),
            new("AI", IconInfo.IsSemiAi),
            new("Lab", IconInfo.IsSemiLab));
        SettingPanel = new SemiSettingPanelViewModel();
        Detail.PropertyChanged += (_, _) => SettingPanel.SetPreview(Detail.IconInfo);
        SettingPanel.SetPreview(Detail.IconInfo);
    }
}
