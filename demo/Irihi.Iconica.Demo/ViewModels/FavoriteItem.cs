using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public sealed record FavoritePreview(IconInfo Icon, IconConfiguration Configuration);

public sealed class FavoriteItem : ObservableObject, IIconDetail
{
    public IconInfo Icon { get; }
    public IconInfo IconInfo => Icon;
    public string Library { get; }
    public LibraryVersion VersionInfo => LibraryVersions.GetForIcon(Library, Icon);
    public object Glyph => Preview;
    public IExportSettings Settings { get; }
    public FavoritePreview Preview => new(Icon, Configuration);
    public IconConfiguration Configuration => IconConfiguration.Capture(Settings, Icon, Settings.IsDark);

    public FavoriteItem(IconInfo icon, IExportSettings settings)
    {
        Icon = icon;
        Settings = settings;
        Library = Configuration.Library == "Semi.Lab" ? "Semi" : Configuration.Library;
        settings.PropertyChanged += OnSettingsChanged;
        if (settings.Stroke != null) settings.Stroke.PropertyChanged += OnSettingsChanged;
    }

    private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(Configuration));
        OnPropertyChanged(nameof(Preview));
        OnPropertyChanged(nameof(Glyph));
    }
}
