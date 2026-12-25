using System.Runtime.Versioning;
using System.Runtime.InteropServices.JavaScript;
using Irihi.Iconica.Demo.Localization;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Browser;

[assembly: SupportedOSPlatform("browser")]

namespace Irihi.Iconica.Demo.Browser;

internal sealed partial class Program
{
    private static Task Main(string[] args)
    {
        Languages.SavePreference = SaveLanguage;
        Languages.Initialize(ReadLanguage(), SystemLanguage());
        return BuildAvaloniaApp().WithFont_SourceHanSansCN().StartBrowserAppAsync("out");
    }

    [JSImport("globalThis.iconicaLocale.read")]
    private static partial string? ReadLanguage();

    [JSImport("globalThis.iconicaLocale.system")]
    private static partial string? SystemLanguage();

    [JSImport("globalThis.iconicaLocale.save")]
    private static partial void SaveLanguage(string language);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>();
}
