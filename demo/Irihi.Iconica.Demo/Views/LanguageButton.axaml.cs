using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Irihi.Iconica.Demo.Localization;

namespace Irihi.Iconica.Demo.Views;

public partial class LanguageButton : UserControl
{
    public LanguageButton()
    {
        InitializeComponent();
        RefreshLanguage();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Languages.Changed += RefreshLanguage;
        RefreshLanguage();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Languages.Changed -= RefreshLanguage;
        base.OnDetachedFromVisualTree(e);
    }

    private void RefreshLanguage()
    {
        var chinese = Languages.Culture.Name == "zh-Hans";
        LanguageToggle.IsChecked = chinese;
        var label = chinese ? "Switch to English" : "切换到简体中文";
        ToolTip.SetTip(LanguageToggle, label);
        AutomationProperties.SetName(LanguageToggle, label);
    }

    private void OnToggle(object? sender, RoutedEventArgs e) => Languages.Select(LanguageToggle.IsChecked == true);
}
