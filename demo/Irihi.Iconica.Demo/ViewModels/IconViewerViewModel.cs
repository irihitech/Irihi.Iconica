using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.ViewModels;

public record IconFamily(string Name, Func<IconInfo, bool>? Matches = null);

public partial class IconViewerViewModel : ObservableObject
{
    private readonly IReadOnlyList<IconInfo> _source;

    public IconDetailViewModel Detail { get; }

    [ObservableProperty] public partial List<IconCategoryGroup> Groups { get; set; } = [];
    [ObservableProperty] public partial string? SearchInput { get; set; }
    public IReadOnlyList<IconFamily> Families { get; }
    public bool HasFamilies => Families.Count > 0;
    [ObservableProperty] public partial int FamilyIndex { get; set; }
    [ObservableProperty] public partial string EmptyMessage { get; set; } = "";

    public IconViewerViewModel(IReadOnlyList<IconInfo> source, IconDetailViewModel detail, params IconFamily[] families)
    {
        _source = source;
        Families = families;
        Detail = detail;
        Reload();
    }

    partial void OnFamilyIndexChanged(int value) => Reload();
    partial void OnSearchInputChanged(string? value) => Reload();

    public void Select(IconInfo icon)
    {
        Detail.IconInfo = icon;
    }

    private void Reload()
    {
        var query = SearchInput?.Trim();
        IEnumerable<IconInfo> source = _source;
        if (Families.ElementAtOrDefault(FamilyIndex)?.Matches is { } matches) source = source.Where(matches);
        if (!string.IsNullOrEmpty(query)) source = source.Where(i => i.MatchesSearch(query));

        var items = source.ToList();
        if (Detail.IconInfo is not { } selected || !items.Contains(selected))
            Detail.IconInfo = items.FirstOrDefault();

        EmptyMessage = items.Count > 0 ? "" : "没有匹配的图标";
        Groups = items.GroupBy(i => i.Category)
                .Select(g => new IconCategoryGroup(g.Key, g.First().CategoryChinese, g.ToList()))
                .ToList();
    }
}
