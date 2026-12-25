using System.Text.Encodings.Web;
using System.Text.Json;
using System.Xml.Linq;

namespace IconGenerator.Shared;

public sealed record CatalogIcon(
    string Package,
    string ClassName,
    string Type,
    string Name,
    string Title,
    string Category,
    string CategoryChinese,
    IEnumerable<string> Keywords,
    string Namespace,
    string Prefix)
{
    public string PackageVersion { get; init; } = "";
}

public static class IconCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static CatalogIcon Create(string set, string className, string name, string title,
        string category, string categoryChinese, IEnumerable<string> keywords)
    {
        var (package, typeNamespace, uri, prefix) = set switch
        {
            "IconPark" => ("IconPark", "IconPark.Icons", "iconpark", "iconpark"),
            "Semi" => ("Semi", "Semi.Icons", "semi", "semiicon"),
            "Semi.Lab" => ("Semi.Lab", "Semi.Lab", "semi/lab", "semilabicon"),
            "TDesign" => ("TDesign", "TDesign.Icons", "tdesign", "tdicon"),
            "Lucide" => ("Lucide", "Lucide.Icons", "lucide", "lucide"),
            _ => throw new ArgumentOutOfRangeException(nameof(set)),
        };
        return new($"Irihi.Iconica.{package}", className, $"Irihi.Iconica.{typeNamespace}.{className}",
            name, title, category, categoryChinese,
            keywords.Append(name).Append(className).Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
            $"https://irihi.tech/iconica/{uri}", prefix);
    }

    public static Task StageAsync(GenerationOutput output, string root, string set, IEnumerable<CatalogIcon> icons)
    {
        var package = "Irihi.Iconica." + set;
        var project = Path.Combine(root, "src", package, package + ".csproj");
        var version = XDocument.Load(project).Descendants("Version").Single().Value;
        var lines = icons.OrderBy(i => i.ClassName, StringComparer.Ordinal)
            .Select(i => JsonSerializer.Serialize(i with { PackageVersion = version }, JsonOptions));
        var content = string.Join("\n", lines) + "\n";
        return output.StageFileAsync(Path.Combine(root, ".agents", "skills", "irihi-iconica",
            "assets", "catalog", set + ".jsonl"), content);
    }
}
