using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public record ExportColor(string Property, string LightColor, string DarkColor);

public interface IExportSettings : System.ComponentModel.INotifyPropertyChanged
{
    IExportSettings Snapshot();
    bool IsDark { get; }
    double Size { get; }
    double StrokeWidth { get; }
    StrokeOptions? Stroke => null;
    string ElementPrefix { get; }
    string Mode { get; }
    IReadOnlyList<ExportColor> ExportColors { get; }
}

public sealed record IconConfiguration(
    string Library, string ClassName, string ElementPrefix, double Size, string? Mode,
    double? StrokeWidth, string? LineCap, string? LineJoin, ImmutableDictionary<string, string> Colors)
{
    public static IconConfiguration Capture(IExportSettings settings, IconInfo icon, bool dark)
    {
        var lab = settings is SemiSettingPanelViewModel && IconInfo.IsSemiLab(icon);
        var library = settings switch
        {
            LucideSettingPanelViewModel => "Lucide",
            IconParkSettingPanelViewModel => "IconPark",
            TDesignSettingPanelViewModel => "TDesign",
            SemiSettingPanelViewModel => lab ? "Semi.Lab" : "Semi",
            _ => throw new NotSupportedException(settings.ElementPrefix)
        };
        var colors = ImmutableDictionary.CreateBuilder<string, string>();
        if (!lab)
        {
            foreach (var color in settings.ExportColors)
            {
                if (icon.IsFillOnly && color.Property != "Stroke1") continue;
                colors.Add(color.Property, dark ? color.DarkColor : color.LightColor);
            }
        }
        var stroke = icon.IsFillOnly ? null : settings.Stroke;
        return new(library, icon.ClassName, lab ? "semilabicon" : settings.ElementPrefix, settings.Size,
            icon.IsFillOnly || string.IsNullOrEmpty(settings.Mode) ? null : settings.Mode,
            stroke == null ? null : settings.StrokeWidth, stroke?.Cap.ToString(), stroke?.Join.ToString(),
            colors.ToImmutable());
    }

    // The host AXAML file declares the library prefix on its root element.
    public string ToXaml()
    {
        var size = Size.ToString(CultureInfo.InvariantCulture);
        var markup = new StringBuilder($"<{ElementPrefix}:{ClassName} Width=\"{size}\" Height=\"{size}\"");
        foreach (var (property, value) in Colors)
            markup.AppendLine().Append($"    {property}=\"{value}\"");
        if (StrokeWidth is { } width)
            markup.AppendLine().Append($"    StrokeWidth=\"{width.ToString(CultureInfo.InvariantCulture)}\" LineCap=\"{LineCap}\" LineJoin=\"{LineJoin}\"");
        if (Mode != null)
            markup.AppendLine().Append($"    Mode=\"{Mode}\"");
        return markup.Append(" />").ToString();
    }
}
