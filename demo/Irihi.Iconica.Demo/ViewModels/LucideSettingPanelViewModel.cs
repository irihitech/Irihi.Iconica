using System;
using System.Collections.Generic;
using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;

namespace Irihi.Iconica.Demo.ViewModels;

public partial class LucideSettingPanelViewModel : ObservableObject, IExportSettings
{
    private readonly IMessenger? _gallery;
    private ThemeVariant? _theme;
    private Color _light = Colors.Black;
    private Color _dark = Colors.White;

    public LucideSettingPanelViewModel() : this(WeakReferenceMessenger.Default) { }

    private LucideSettingPanelViewModel(IMessenger? gallery)
    {
        _gallery = gallery;
        WeakReferenceMessenger.Default.Register<LucideSettingPanelViewModel, ThemeVariant>(this,
            (recipient, theme) => recipient.OnThemeChanged(theme));
    }

    [ObservableProperty] public partial double Size { get; set; } = 24;
    private double _strokeWidth = 2;
    public double StrokeWidth
    {
        get => _strokeWidth;
        set
        {
            if (!double.IsFinite(value)) return;
            var normalized = Math.Round(Math.Clamp(value, 0.5, 3) * 2, MidpointRounding.AwayFromZero) / 2;
            if (SetProperty(ref _strokeWidth, normalized))
                OnStrokeWidthChanged(normalized);
            else if (value != normalized)
                OnPropertyChanged();
        }
    }
    [ObservableProperty] public partial Color? StrokeColor { get; set; } = Colors.Black;
    public StrokeOptions Stroke { get; } = new();

    partial void OnSizeChanged(double value) =>
        _gallery?.Send(new SizeResourceChangeMessage(value), MessengerChannels.Lucide);

    private void OnStrokeWidthChanged(double value) =>
        _gallery?.Send(new StrokeWidthResourceChangeMessage(value), MessengerChannels.Lucide);

    partial void OnStrokeColorChanged(Color? value)
    {
        if (value is not { } color) return;
        if (_theme == ThemeVariant.Dark) _dark = color;
        else _light = color;
        _gallery?.Send(new ColorResourceChangeMessage(color, nameof(StrokeColor)), MessengerChannels.Lucide);
    }

    private void OnThemeChanged(ThemeVariant theme)
    {
        _theme = theme;
        OnPropertyChanged(nameof(IsDark));
        StrokeColor = theme == ThemeVariant.Dark ? _dark : _light;
        _gallery?.Send(new ColorResourceChangeMessage(StrokeColor, nameof(StrokeColor)), MessengerChannels.Lucide);
    }

    [RelayCommand]
    private void Reset()
    {
        Size = 24;
        StrokeWidth = 2;
        Stroke.Reset();
        _light = Colors.Black;
        _dark = Colors.White;
        OnThemeChanged(_theme ?? ThemeVariant.Light);
    }

    public IExportSettings Snapshot()
    {
        var copy = new LucideSettingPanelViewModel(null)
        {
            _light = _light, _dark = _dark, Size = Size, StrokeWidth = StrokeWidth,
            Stroke = { Cap = Stroke.Cap, Join = Stroke.Join }
        };
        copy.OnThemeChanged(_theme ?? ThemeVariant.Light);
        return copy;
    }

    public bool IsDark => _theme == ThemeVariant.Dark;
    public string ElementPrefix => "lucide";
    public string Mode => string.Empty;
    public IReadOnlyList<ExportColor> ExportColors => [new("Stroke", _light.ToString(), _dark.ToString())];
}
