import { dotnet } from './_framework/dotnet.js'

const is_browser = typeof window != "undefined";
if (!is_browser) throw new Error(`Expected to be running in a browser`);

globalThis.iconicaLocale = {
    read: () => {
        try { return localStorage.getItem("iconica.language"); }
        catch { return null; }
    },
    system: () => navigator.language,
    save: (language) => {
        try { localStorage.setItem("iconica.language", language); }
        catch { /* Storage may be unavailable in private browsing. */ }
    }
};

const dotnetRuntime = await dotnet
    .withDiagnosticTracing(false)
    .withApplicationArgumentsFromQuery()
    .create();

const config = dotnetRuntime.getConfig();

await dotnetRuntime.runMain(config.mainAssemblyName, [globalThis.location.href]);
