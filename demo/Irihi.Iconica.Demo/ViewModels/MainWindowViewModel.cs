using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Irihi.Iconica.Demo.Views;
using Ursa.Controls;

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

    public ExportViewModel CreateExport()
    {
        IExportSettings settings = SelectedTabIndex switch
        {
            0 => IconParkPage.SettingPanel,
            1 => TDesignPage.SettingPanel,
            _ => SemiPage.SettingPanel,
        };
        return new ExportViewModel(settings, Viewer.Detail.IconInfo);
    }

    [RelayCommand]
    private async Task OnSaveDialogAsync()
    {
        var vm = CreateExport();
        await OverlayDialog.ShowStandardAsync<ExportView, ExportViewModel>(vm,
            options: new OverlayDialogOptions
            {
                Title = "代码与样式",
                Buttons = DialogButton.None
            });
    }
}