using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public class TDesignPageViewModel
{
    public IconViewerViewModel Viewer { get; }
    public IconDetailViewModel Detail { get; }
    public TDesignSettingPanelViewModel SettingPanel { get; }

    public TDesignPageViewModel()
    {
        Detail = new IconDetailViewModel("TDesign");
        Viewer = new IconViewerViewModel(IconInfo.TDesignIconInfos, Detail,
            new("Outline", IconInfo.IsOutline),
            new("Filled", IconInfo.IsFilled));
        SettingPanel = new TDesignSettingPanelViewModel();
        Detail.PropertyChanged += (_, _) => UpdateSettings();
        UpdateSettings();
    }

    private void UpdateSettings()
    {
        SettingPanel.IsFillOnly = Detail.IconInfo?.IsFillOnly ?? true;
    }
}
