using System;
using System.Globalization;
using Irihi.Lingua;

namespace Irihi.Iconica.Demo.Localization;

[LinguaManager("./Localization/Strings.resx")]
public partial class LanguageManager;

public static class Languages
{
    public static CultureInfo Culture { get; private set; } = CultureInfo.InvariantCulture;
    public static event Action? Changed;
    public static Action<string>? SavePreference { get; set; }

    public static void Initialize(string? preference, string? systemLanguage = null)
    {
        var language = preference is "zh-Hans" or "en" ? preference : systemLanguage ?? CultureInfo.CurrentUICulture.Name;
        Apply(language.StartsWith("zh", StringComparison.OrdinalIgnoreCase), false);
    }

    public static void Select(bool chinese) => Apply(chinese, true);

    private static void Apply(bool chinese, bool save)
    {
        Culture = chinese ? new CultureInfo("zh-Hans") : CultureInfo.InvariantCulture;
        LanguageManager.Instance.UpdateCulture(Culture);
        Changed?.Invoke();
        if (save) SavePreference?.Invoke(chinese ? "zh-Hans" : "en");
    }

    public static string Text(string key)
    {
        string? value = null;
        using var subscription = LanguageManager.Instance.GetObservable(key)?.Subscribe(new TextObserver(v => value = v));
        return value ?? key;
    }

    private sealed class TextObserver(Action<string?> next) : IObserver<string?>
    {
        public void OnNext(string? value) => next(value);
        public void OnError(Exception error) { }
        public void OnCompleted() { }
    }
}
