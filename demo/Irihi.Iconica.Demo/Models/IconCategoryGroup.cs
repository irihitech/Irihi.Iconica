using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Irihi.Iconica.Demo.Localization;

namespace Irihi.Iconica.Demo.Models;

public class IconCategoryGroup : ObservableObject
{
    public IconCategoryGroup(string category, string categoryChinese, List<IconInfo> icons)
    {
        Category = category;
        CategoryChinese = categoryChinese;
        Items = icons;
    }

    public string Category { get; }

    public string CategoryChinese { get; }

    public List<IconInfo> Items { get; }

    public string DisplayCategory => Languages.Culture.Name == "zh-Hans" && !string.IsNullOrEmpty(CategoryChinese)
        ? CategoryChinese : Category;

    public void RefreshLanguage()
    {
        OnPropertyChanged(nameof(DisplayCategory));
        OnPropertyChanged(nameof(CategoryDisplay));
    }

    public string CategoryDisplay => $"{DisplayCategory} ({Items.Count})";
}