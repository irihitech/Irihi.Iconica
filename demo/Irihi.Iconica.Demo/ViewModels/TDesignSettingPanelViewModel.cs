using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Irihi.Iconica.Demo.Messages;
using Irihi.Iconica.TDesign;

namespace Irihi.Iconica.Demo.ViewModels;

public partial class TDesignSettingPanelViewModel : ObservableObject, IExportSettings
{
    private readonly Color? _lightDefaultFill1Color = Color.Parse("#02D8F2");
    private readonly Color? _lightDefaultFill2Color = Color.Parse("#FFAA75");
    private readonly Color? _lightDefaultStroke1Color = Colors.Black;
    private readonly Color? _lightDefaultStroke2Color = Color.Parse("#0262F8");

    private readonly Color? _darkDefaultFill1Color = Color.Parse("#02D8F2");
    private readonly Color? _darkDefaultFill2Color = Color.Parse("#FFAA75");
    private readonly Color? _darkDefaultStroke1Color = Colors.White;
    private readonly Color? _darkDefaultStroke2Color = Color.Parse("#0262F8");

    internal Color? _lightFill1Color = Color.Parse("#02D8F2");
    internal Color? _lightFill2Color = Color.Parse("#FFAA75");
    internal Color? _lightStroke1Color = Colors.Black;
    internal Color? _lightStroke2Color = Color.Parse("#0262F8");

    internal Color? _darkFill1Color = Color.Parse("#02D8F2");
    internal Color? _darkFill2Color = Color.Parse("#FFAA75");
    internal Color? _darkStroke1Color = Colors.White;
    internal Color? _darkStroke2Color = Color.Parse("#0262F8");

    private ThemeVariant? _currentThemeVariant;

    [ObservableProperty] public partial Color? Fill1Color { get; set; } = Color.Parse("#02D8F2");
    [ObservableProperty] public partial Color? Fill2Color { get; set; } = Color.Parse("#FFAA75");
    [ObservableProperty] public partial Color? Stroke1Color { get; set; } = Colors.Black;
    [ObservableProperty] public partial Color? Stroke2Color { get; set; } = Color.Parse("#0262F8");
    [ObservableProperty] public partial double Size { get; set; }
    [ObservableProperty] public partial double StrokeWidth { get; set; }

    private readonly IMessenger? _gallery;

    public TDesignSettingPanelViewModel() : this(WeakReferenceMessenger.Default) { }

    private TDesignSettingPanelViewModel(IMessenger? gallery)
    {
        _gallery = gallery;
        WeakReferenceMessenger.Default.Register<TDesignSettingPanelViewModel, ThemeVariant>(this, OnActualThemeChanged);
        Size = 24;
        StrokeWidth = 2;
    }

    partial void OnFill1ColorChanged(Color? value)
    {
        _gallery?.Send(new ColorResourceChangeMessage(value, nameof(Fill1Color)),
            MessengerChannels.TDesign);
        SaveToThemeCache(value, ref _lightFill1Color, ref _darkFill1Color);
    }

    partial void OnFill2ColorChanged(Color? value)
    {
        _gallery?.Send(new ColorResourceChangeMessage(value, nameof(Fill2Color)),
            MessengerChannels.TDesign);
        SaveToThemeCache(value, ref _lightFill2Color, ref _darkFill2Color);
    }

    partial void OnStroke1ColorChanged(Color? value)
    {
        _gallery?.Send(new ColorResourceChangeMessage(value, nameof(Stroke1Color)),
            MessengerChannels.TDesign);
        SaveToThemeCache(value, ref _lightStroke1Color, ref _darkStroke1Color);
    }

    partial void OnStroke2ColorChanged(Color? value)
    {
        _gallery?.Send(new ColorResourceChangeMessage(value, nameof(Stroke2Color)),
            MessengerChannels.TDesign);
        SaveToThemeCache(value, ref _lightStroke2Color, ref _darkStroke2Color);
    }

    partial void OnSizeChanged(double value)
    {
        _gallery?.Send(new SizeResourceChangeMessage(value), MessengerChannels.TDesign);
    }

    partial void OnStrokeWidthChanged(double value)
    {
        _gallery?.Send(new StrokeWidthResourceChangeMessage(value), MessengerChannels.TDesign);
    }

    partial void OnSelectedModeChanged(IconMode value)
    {
        _gallery?.Send(new TDesignModeResourceChangeMessage(value), MessengerChannels.TDesign);
    }

    private void SaveToThemeCache(Color? value, ref Color? light, ref Color? dark)
    {
        if (_currentThemeVariant == ThemeVariant.Light)
        {
            light = value;
        }
        else if (_currentThemeVariant == ThemeVariant.Dark)
        {
            dark = value;
        }
    }

    [RelayCommand]
    private void Reset()
    {
        Size = 24;
        if (IsFillOnly)
        {
            Stroke1Color = _currentThemeVariant == ThemeVariant.Dark
                ? _darkDefaultStroke1Color : _lightDefaultStroke1Color;
            return;
        }

        Stroke.Reset();
        StrokeWidth = 2;
        SelectedMode = IconMode.FilledMultiple;
        if (_currentThemeVariant == ThemeVariant.Light)
        {
            Stroke1Color = _lightDefaultStroke1Color;
            Fill1Color = _lightDefaultFill1Color;
            Stroke2Color = _lightDefaultStroke2Color;
            Fill2Color = _lightDefaultFill2Color;
        }
        else if (_currentThemeVariant == ThemeVariant.Dark)
        {
            Stroke1Color = _darkDefaultStroke1Color;
            Fill1Color = _darkDefaultFill1Color;
            Stroke2Color = _darkDefaultStroke2Color;
            Fill2Color = _darkDefaultFill2Color;
        }
    }

    private void OnActualThemeChanged(TDesignSettingPanelViewModel recipient, ThemeVariant message)
    {
        _currentThemeVariant = message;
        OnPropertyChanged(nameof(IsDark));
        if (message == ThemeVariant.Light)
        {
            Fill1Color = _lightFill1Color;
            Fill2Color = _lightFill2Color;
            Stroke1Color = _lightStroke1Color;
            Stroke2Color = _lightStroke2Color;
        }
        else if (message == ThemeVariant.Dark)
        {
            Fill1Color = _darkFill1Color;
            Fill2Color = _darkFill2Color;
            Stroke1Color = _darkStroke1Color;
            Stroke2Color = _darkStroke2Color;
        }
    }

    #region Modes

    [NotifyPropertyChangedFor(nameof(ShowStroke2), nameof(ShowFill1), nameof(ShowFill2))]
    [ObservableProperty] public partial bool IsFillOnly { get; set; }

    public bool ShowStroke2 => !IsFillOnly && SelectedMode is IconMode.OutlineDouble or IconMode.FilledMultiple;
    public bool ShowFill1 => !IsFillOnly && SelectedMode is IconMode.FilledDouble or IconMode.FilledMultiple;
    public bool ShowFill2 => !IsFillOnly && SelectedMode == IconMode.FilledMultiple;

    [NotifyPropertyChangedFor(nameof(ShowStroke2), nameof(ShowFill1), nameof(ShowFill2))]
    [ObservableProperty] public partial IconMode SelectedMode { get; set; } = IconMode.FilledMultiple;

    public ObservableCollection<IconMode> Modes { get; set; } =
        [IconMode.OutlineSingle, IconMode.OutlineDouble, IconMode.FilledDouble, IconMode.FilledMultiple];

    #endregion

    // Comparison edits follow theme switches but never broadcast to the library page.
    public IExportSettings Snapshot()
    {
        var copy = new TDesignSettingPanelViewModel(null)
        {
            Size = Size,
            _lightFill1Color = this._lightFill1Color,
            _lightFill2Color = this._lightFill2Color,
            _lightStroke1Color = this._lightStroke1Color,
            _lightStroke2Color = this._lightStroke2Color,
            _darkFill1Color = this._darkFill1Color,
            _darkFill2Color = this._darkFill2Color,
            _darkStroke1Color = this._darkStroke1Color,
            _darkStroke2Color = this._darkStroke2Color,
            SelectedMode = SelectedMode,
            StrokeWidth = StrokeWidth,
            Stroke = { Cap = Stroke.Cap, Join = Stroke.Join },
            IsFillOnly = IsFillOnly,
        };
        copy.OnActualThemeChanged(copy, _currentThemeVariant ?? ThemeVariant.Light);
        return copy;
    }

    public bool IsDark => _currentThemeVariant == ThemeVariant.Dark;

    #region IExportSettings

    public string ElementPrefix => "tdicon";
    public StrokeOptions Stroke { get; } = new();
    public string Mode => SelectedMode.ToString();

    public IReadOnlyList<ExportColor> ExportColors =>
    [
        new("Fill1", _lightFill1Color!.Value.ToString(), _darkFill1Color!.Value.ToString()),
        new("Fill2", _lightFill2Color!.Value.ToString(), _darkFill2Color!.Value.ToString()),
        new("Stroke1", _lightStroke1Color!.Value.ToString(), _darkStroke1Color!.Value.ToString()),
        new("Stroke2", _lightStroke2Color!.Value.ToString(), _darkStroke2Color!.Value.ToString())
    ];

    #endregion
}