using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public class IconParkPageViewModel
{
    public IconViewerViewModel Viewer { get; }
    public IconDetailViewModel Detail { get; }
    public IconParkSettingPanelViewModel SettingPanel { get; }

    public IconParkPageViewModel()
    {
        Detail = new IconDetailViewModel("IconPark");
        Viewer = new IconViewerViewModel(IconInfo.IconInfos, Detail);
        SettingPanel = new IconParkSettingPanelViewModel();
    }
}
