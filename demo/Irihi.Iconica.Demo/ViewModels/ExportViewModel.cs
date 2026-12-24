using Avalonia.Media;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public partial class ExportViewModel : ObservableObject
{
    private readonly IExportSettings _settings;
    private readonly IconInfo? _iconInfo;

    [ObservableProperty] public partial string? GlobalStyle { get; set; }
    [ObservableProperty] public partial string? GlobalResource { get; set; }
    [ObservableProperty] public partial string? Icon { get; set; }
    [ObservableProperty] public partial bool UseLocalColor { get; set; }
    [ObservableProperty] public partial bool HasIconInfo { get; set; }

    public string? ClassName => _iconInfo?.ClassName;
    public string NamespaceDeclaration => $"xmlns:{Prefix}=\"{XmlNamespace}\"";
    public bool IsLab => _iconInfo != null && IconInfo.IsSemiLab(_iconInfo) && _settings is SemiSettingPanelViewModel;
    private string Prefix => IsLab ? "semilabicon" : _settings.ElementPrefix;
    public string XmlNamespace => IsLab ? "https://irihi.tech/iconica/semi/lab" : _settings.XmlNamespace;

    public string? ClipboardMarkup(bool dark) => BuildIcon(dark);

    public ExportViewModel(IExportSettings settings, IconInfo? iconType)
    {
        _settings = settings;
        _iconInfo = iconType;
        HasIconInfo = iconType is not null;
        GenerateGlobalStyle();
        GenerateGlobalResource();
        GenerateIcon();
    }

    private void GenerateGlobalStyle()
    {
        var setters = string.Join("\n",
            _settings.ExportColors.Select(c =>
                $$"""
                      <Setter Property="{{c.Property}}" Value="{DynamicResource Icon{{c.Property}}Brush}" />
                  """));

        GlobalStyle =
            $"""
             <Style Selector=":is({_settings.StyleSelector})">
             {setters}
             </Style>
             """;
    }

    private void GenerateGlobalResource()
    {
        var light = string.Join("\n",
            _settings.ExportColors.Select(c =>
                $"""
                             <SolidColorBrush x:Key="Icon{c.Property}Brush" Color="{c.LightColor}" />
                 """));
        var dark = string.Join("\n",
            _settings.ExportColors.Select(c =>
                $"""
                             <SolidColorBrush x:Key="Icon{c.Property}Brush" Color="{c.DarkColor}" />
                 """));

        GlobalResource =
            $"""
             <ResourceDictionary>
                 <ResourceDictionary.ThemeDictionaries>
                     <ResourceDictionary x:Key="Light">
             {light}
                     </ResourceDictionary>
                     <ResourceDictionary x:Key="Dark">
             {dark}
                     </ResourceDictionary>
                 </ResourceDictionary.ThemeDictionaries>
             </ResourceDictionary>
             """;
    }

    private void GenerateIcon() => Icon = BuildIcon(null);

    private string? BuildIcon(bool? dark)
    {
        if (_iconInfo is null) return null;
        var xmlns = dark.HasValue ? $" {NamespaceDeclaration}" : "";
        var element =
            $"""
             <{Prefix}:{_iconInfo.ClassName}{xmlns}
                 Width="{_settings.Size.ToString(System.Globalization.CultureInfo.InvariantCulture)}"
                 Height="{_settings.Size.ToString(System.Globalization.CultureInfo.InvariantCulture)}"
             """;
        var fillOnly = _iconInfo.IsFillOnly;
        if (!IsLab && (UseLocalColor || dark.HasValue))
        {
            var colorProps = string.Join("\n",
                _settings.ExportColors.Where(c => !fillOnly || c.Property == "Stroke1")
                    .Select(c => dark.HasValue
                    ? $"    {c.Property}=\"{(dark.Value ? c.DarkColor : c.LightColor)}\""
                    : $$"""
                          {{c.Property}}="{DynamicResource Icon{{c.Property}}Brush}"
                      """));
            element =
                $"""
                 {element}
                 {colorProps}
                 """;
        }

        if (!IsLab && !fillOnly)
        {
            element =
                $"""
                 {element}
                     StrokeWidth="{_settings.StrokeWidth.ToString(System.Globalization.CultureInfo.InvariantCulture)}"
                     LineCap="{_settings.Stroke?.Cap ?? PenLineCap.Round}"
                     LineJoin="{_settings.Stroke?.Join ?? PenLineJoin.Round}"
                 """;
        }

        if (!fillOnly && !string.IsNullOrEmpty(_settings.Mode))
        {
            element =
                $"""
                 {element}
                     Mode="{_settings.Mode}"
                 """;
        }

        return $"{element} />";
    }

    partial void OnUseLocalColorChanged(bool value)
    {
        GenerateIcon();
    }
}
