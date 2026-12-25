using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;
using Irihi.Iconica.Demo.Models;
using Irihi.Iconica.Demo.Localization;

namespace Irihi.Iconica.Demo.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel()
    {
        Favorites.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasFavorites));
            RefreshFavorites();
        };
        IconParkPage = new IconParkPageViewModel();
        TDesignPage = new TDesignPageViewModel();
        SemiPage = new SemiPageViewModel();
        LucidePage = new LucidePageViewModel();
        WeakReferenceMessenger.Default.Register<MainWindowViewModel, IconTagRequestedMessage>(this,
            static (recipient, message) => recipient.NavigateToTag(message));
        Languages.Changed += () =>
        {
            foreach (var item in Favorites) item.Icon.RefreshLanguage();
        };
    }

    private void NavigateToTag(IconTagRequestedMessage message)
    {
        if (ShowingFavorites)
        {
            FavoriteSearch = message.Tag.Text;
            return;
        }

        var index = message.Library switch
        {
            "IconPark" => 0,
            "TDesign" => 1,
            "Semi" or "Semi.Lab" => 2,
            "Lucide" => 3,
            _ => -1
        };
        if (index < 0) return;
        SelectedTabIndex = index;
        Viewer.NavigateToTag(message.Icon, message.Tag);
    }

    public IconParkPageViewModel IconParkPage { get; }
    public TDesignPageViewModel TDesignPage { get; }
    public SemiPageViewModel SemiPage { get; }
    public LucidePageViewModel LucidePage { get; }

    public IconViewerViewModel Viewer => SelectedTabIndex switch
    {
        0 => IconParkPage.Viewer,
        1 => TDesignPage.Viewer,
        2 => SemiPage.Viewer,
        _ => LucidePage.Viewer
    };

    [ObservableProperty] public partial bool ListMode { get; set; }
    [NotifyPropertyChangedFor(nameof(Viewer))]
    [NotifyPropertyChangedFor(nameof(ShowingFavorites))]
    [ObservableProperty] public partial int SelectedTabIndex { get; set; }
    [ObservableProperty] public partial bool IconParkPageVisible { get; set; } = true;
    [ObservableProperty] public partial bool TDesignPageVisible { get; set; }
    [ObservableProperty] public partial bool SemiPageVisible { get; set; }

    [ObservableProperty] public partial bool LucidePageVisible { get; set; }

    partial void OnSelectedTabIndexChanged(int value)
    {
        IconParkPageVisible = value == 0;
        TDesignPageVisible = value == 1;
        SemiPageVisible = value == 2;
        LucidePageVisible = value == 3;
    }

    private IExportSettings GallerySettings => SelectedTabIndex switch
    {
        0 => IconParkPage.SettingPanel,
        1 => TDesignPage.SettingPanel,
        2 => SemiPage.SettingPanel,
        _ => LucidePage.SettingPanel,
    };

    [ObservableProperty] public partial string? FavoriteSearch { get; set; }
    [NotifyPropertyChangedFor(nameof(HasResults), nameof(NoMatches))]
    [ObservableProperty] public partial IReadOnlyList<FavoriteItem> FilteredFavorites { get; private set; } = [];
    public bool NoMatches => HasFavorites && !HasResults;
    public bool HasResults => FilteredFavorites.Count > 0;

    partial void OnFavoriteSearchChanged(string? value) => RefreshFavorites();

    private void RefreshFavorites()
    {
        var query = FavoriteSearch?.Trim();
        var previous = ActiveFavorite;
        var matches = Favorites.Where(item => string.IsNullOrEmpty(query)
            || item.Library.Contains(query, StringComparison.OrdinalIgnoreCase)
            || item.Icon.MatchesSearch(query)).ToList();
        FilteredFavorites = matches;
        ActiveFavorite = previous != null && matches.Contains(previous) ? previous : matches.FirstOrDefault();
    }

    public bool HasFavorites => Favorites.Count > 0;
    public ObservableCollection<FavoriteItem> Favorites { get; } = [];
    [ObservableProperty] public partial FavoriteItem? ActiveFavorite { get; set; }
    public bool ShowingFavorites => SelectedTabIndex == 4;
    public IconInfo? CurrentIcon => ShowingFavorites ? ActiveFavorite?.Icon : Viewer.Detail.IconInfo;

    [RelayCommand]
    private void ToggleFavorite()
    {
        if (CurrentIcon is not { } icon) return;
        if (Favorites.FirstOrDefault(item => item.Icon == icon) is { } existing)
        {
            icon.IsFavorite = false;
            Favorites.Remove(existing);
            return;
        }

        var item = new FavoriteItem(icon, GallerySettings.Snapshot());
        Favorites.Add(item);
        icon.IsFavorite = true;
        if (FilteredFavorites.Contains(item)) ActiveFavorite = item;
    }

    [RelayCommand]
    private void ClearFavorites()
    {
        foreach (var item in Favorites) item.Icon.IsFavorite = false;
        ActiveFavorite = null;
        Favorites.Clear();
    }

    public IconConfiguration? CurrentConfiguration(bool dark) =>
        ShowingFavorites ? ActiveFavorite?.Configuration :
        CurrentIcon is { } icon ? IconConfiguration.Capture(GallerySettings, icon, dark) : null;
}
