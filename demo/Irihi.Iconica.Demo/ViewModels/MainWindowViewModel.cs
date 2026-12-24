using CommunityToolkit.Mvvm.ComponentModel;

namespace Irihi.Iconica.Demo.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel()
    {
        IconParkPage = new IconParkPageViewModel();
        TDesignPage = new TDesignPageViewModel();
        SemiPage = new SemiPageViewModel();
    }

    public IconParkPageViewModel IconParkPage { get; }
    public TDesignPageViewModel TDesignPage { get; }
    public SemiPageViewModel SemiPage { get; }

    public IconViewerViewModel Viewer => SelectedTabIndex switch
    {
        0 => IconParkPage.Viewer,
        1 => TDesignPage.Viewer,
        _ => SemiPage.Viewer
    };

    [ObservableProperty] public partial bool ListMode { get; set; }
    [NotifyPropertyChangedFor(nameof(Viewer))]
    [ObservableProperty] public partial int SelectedTabIndex { get; set; }
    [ObservableProperty] public partial bool IconParkPageVisible { get; set; } = true;
    [ObservableProperty] public partial bool TDesignPageVisible { get; set; }
    [ObservableProperty] public partial bool SemiPageVisible { get; set; }

    partial void OnSelectedTabIndexChanged(int value)
    {
        IconParkPageVisible = value == 0;
        TDesignPageVisible = value == 1;
        SemiPageVisible = value == 2;
    }

    private IExportSettings GallerySettings => SelectedTabIndex switch
    {
        0 => IconParkPage.SettingPanel,
        1 => TDesignPage.SettingPanel,
        _ => SemiPage.SettingPanel,
    };

    public Models.IconInfo? CurrentIcon => Viewer.Detail.IconInfo;
    public IconConfiguration? CurrentConfiguration(bool dark) =>
        CurrentIcon is { } icon ? IconConfiguration.Capture(GallerySettings, icon, dark) : null;
}
