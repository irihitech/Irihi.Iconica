using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Iconica.Demo.Models;
using Irihi.Iconica.Demo.Localization;

namespace Irihi.Iconica.Demo.ViewModels;

public class IconFamily(string name, Func<IconInfo, bool>? matches = null) : ObservableObject
{
    public string Name => name is "Outline" or "Filled" or "SemiFill" or "SemiStroke" ? Languages.Text(name) : name;
    public Func<IconInfo, bool>? Matches { get; } = matches;
    public void RefreshLanguage() => OnPropertyChanged(nameof(Name));
}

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
        Languages.Changed += RefreshLanguage;
    }

    private void RefreshLanguage()
    {
        foreach (var group in Groups) group.RefreshLanguage();
        foreach (var family in Families) family.RefreshLanguage();
        foreach (var icon in _source) icon.RefreshLanguage();
        if (EmptyMessage.Length > 0) EmptyMessage = Languages.Text("NoIcons");
    }

    partial void OnFamilyIndexChanged(int value) => Reload();
    partial void OnSearchInputChanged(string? value) => Reload();

    public void Select(IconInfo icon)
    {
        Detail.IconInfo = icon;
    }

    public void NavigateToTag(IconInfo icon, IconTag tag)
    {
        for (var i = 0; i < Families.Count; i++)
        {
            if (Families[i].Matches?.Invoke(icon) != true) continue;
            FamilyIndex = i;
            break;
        }
        SearchInput = tag.Text;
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

        EmptyMessage = items.Count > 0 ? "" : Languages.Text("NoIcons");
        Groups = items.GroupBy(i => i.Category)
                .Select(g => new IconCategoryGroup(g.Key, g.First().CategoryChinese, g.ToList()))
                .ToList();
    }
}
