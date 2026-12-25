using System.Linq;
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Irihi.Iconica.Demo.Localization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Irihi.Iconica.Demo.Models;

public sealed record IconTag(string Text, bool IsCategory);

public partial class IconInfo : ObservableObject
{
    [ObservableProperty] public partial bool IsSelected { get; set; }
    [ObservableProperty] public partial bool IsFavorite { get; set; }

    public bool MatchesSearch(string query)
    {
        bool Matches(string text) => text.Contains(query, StringComparison.OrdinalIgnoreCase);
        return Matches(CategoryChinese) || Matches(Category) || Matches(Title) || Matches(ClassName)
            || Keywords.Any(Matches) || Tag.Any(Matches);
    }

    private static bool IsChinese => Languages.Culture.Name == "zh-Hans";

    private static bool ContainsHan(string text) =>
        text.Any(c => c is >= '\u3400' and <= '\u9fff' or >= '\uf900' and <= '\ufaff');

    public string DisplayTitle => IsChinese && ContainsHan(Title) ? Title : ClassName;
    public bool HasSecondaryTitle => DisplayTitle != ClassName;

    public void RefreshLanguage()
    {
        OnPropertyChanged(nameof(DisplayTitle));
        OnPropertyChanged(nameof(HasSecondaryTitle));
        OnPropertyChanged(nameof(Tags));
    }

    public IReadOnlyList<IconTag> Tags
    {
        get
        {
            var category = IsChinese && !string.IsNullOrEmpty(CategoryChinese) ? CategoryChinese : Category;
            var tags = Tag.Where(tag => !string.IsNullOrEmpty(tag) && (IsChinese || !ContainsHan(tag)))
                .Where(tag => !string.Equals(tag, category, StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var result = new List<IconTag>();
            if (!string.IsNullOrEmpty(category))
                result.Add(new IconTag(category, true));
            result.AddRange(tags.Select(tag => new IconTag(tag, false)));
            return result;
        }
    }

    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string CategoryChinese { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public List<string> Tag { get; set; } = [];
    public bool Rtl { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public Func<Control>? Creator { get; set; }
    public List<string> Keywords { get; set; } = [];
    public Type? IconType { get; set; }

    // TDesign includes fill-only paths whose class names have no Filled suffix.
    public bool IsFillOnly { get; init; }

    public static bool IsFilled(IconInfo icon) => icon.IsFillOnly;

    /// <summary>TDesign 图标是否 Outline 变体。</summary>
    public static bool IsOutline(IconInfo icon) => !IsFilled(icon);

    /// <summary>Semi 图标是否 Lab（彩色插画）族。</summary>
    public static bool IsSemiLab(IconInfo icon) => icon.Category == "Lab";

    /// <summary>Semi 图标是否 AI 系列（单色/双色/渐变）。</summary>
    public static bool IsSemiAi(IconInfo icon)
        => icon.Category is "One Color" or "Two Color" or "Multiple Color";

    /// <summary>Semi 图标是否线条风变体（类名以 Stroked 结尾，形状仍为填充实现）。
    /// AI 系列的 AIStrokedLevel* 属于 AI 族，不算 Stroked 族。</summary>
    public static bool IsSemiStroked(IconInfo icon)
        => icon.ClassName.EndsWith("Stroked", StringComparison.Ordinal) && !IsSemiAi(icon);

    /// <summary>Semi 图标是否 Fill（实心默认）族。</summary>
    public static bool IsSemiFill(IconInfo icon)
        => !IsSemiLab(icon) && !IsSemiAi(icon) && !IsSemiStroked(icon);
}
