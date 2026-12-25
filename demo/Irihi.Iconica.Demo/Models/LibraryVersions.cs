using System;
using System.Reflection;
using Irihi.Iconica.IconPark;
using Irihi.Iconica.Lucide;
using Irihi.Iconica.Semi;
using Irihi.Iconica.Semi.Lab;
using Irihi.Iconica.TDesign;

namespace Irihi.Iconica.Demo.Models;

public sealed record UpstreamVersion(string? Version, string Commit)
{
    public string Display => Version == null ? "" : $"v{Version}";
}

public static partial class UpstreamVersions;

public sealed record LibraryVersion(string Package, UpstreamVersion Upstream);

public static class LibraryVersions
{
    private static string PackageVersion(Type type)
    {
        var version = type.Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? type.Assembly.GetName().Version?.ToString() ?? "Unknown";
        return version.Split('+')[0];
    }

    public static LibraryVersion GetForIcon(string library, IconInfo? icon) =>
        Get(library == "Semi" && icon != null && IconInfo.IsSemiLab(icon) ? "Semi.Lab" : library);

    public static LibraryVersion Get(string library) => library switch
    {
        "IconPark" => new(PackageVersion(typeof(IconParkBase)), UpstreamVersions.IconPark),
        "TDesign" => new(PackageVersion(typeof(TDesignIconBase)), UpstreamVersions.TDesign),
        "Semi" => new(PackageVersion(typeof(SemiIconBase)), UpstreamVersions.Semi),
        "Semi.Lab" => new(PackageVersion(typeof(SemiLabIconBase)), UpstreamVersions.Semi),
        "Lucide" => new(PackageVersion(typeof(LucideIconBase)), UpstreamVersions.Lucide),
        _ => throw new ArgumentOutOfRangeException(nameof(library))
    };
}
