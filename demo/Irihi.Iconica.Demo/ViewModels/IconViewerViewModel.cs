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

    // The picked scope shows a snapshot taken on entry, so unpinning keeps the
    // tile in place (frameless) until the scope is entered again.
    private List<IconInfo> _pickedSnapshot = [];

    [ObservableProperty] public partial int Scope { get; set; }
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

    partial void OnScopeChanged(int value)
    {
        if (value == 1) _pickedSnapshot = _source.Where(i => i.IsPicked).ToList();
        Reload();
    }
    partial void OnFamilyIndexChanged(int value) => Reload();
    partial void OnSearchInputChanged(string? value) => Reload();

    public void Select(IconInfo icon)
    {
        Detail.IconInfo = icon;
    }

    public void TogglePicked(IconInfo icon)
    {
        icon.IsPicked = !icon.IsPicked;
    }

    private void Reload()
    {
        var query = SearchInput?.Trim();
        IEnumerable<IconInfo> source = Scope == 1 ? _pickedSnapshot : _source;
        if (Families.ElementAtOrDefault(FamilyIndex)?.Matches is { } matches) source = source.Where(matches);
        if (!string.IsNullOrEmpty(query))
        {
            bool Matches(string text) => text.Contains(query, StringComparison.OrdinalIgnoreCase);
            source = source.Where(i => Matches(i.CategoryChinese) || Matches(i.Category) ||
                Matches(i.Title) || Matches(i.ClassName) || i.Keywords.Any(Matches));
        }

        var items = source.ToList();
        if (Detail.IconInfo is not { } selected || !items.Contains(selected))
            Detail.IconInfo = items.FirstOrDefault();

        EmptyMessage = items.Count > 0 ? "" : Scope == 1 && string.IsNullOrEmpty(query) ?
            "暂无已选图标" : "没有匹配的图标";
        Groups = items.GroupBy(i => i.Category)
                .Select(g => new IconCategoryGroup(g.Key, g.First().CategoryChinese, g.ToList()))
                .ToList();
    }
}
