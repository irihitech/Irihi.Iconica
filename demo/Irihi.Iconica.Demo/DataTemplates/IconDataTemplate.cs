using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Irihi.Avalonia.Shared.MarkupExtensions;
using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.DataTemplates;

public sealed class IconDataTemplate : IMarkupExtension<IDataTemplate>, IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is IconInfo i)
        {
            return i.Creator?.Invoke();
        }

        return null;
    }

    public bool Match(object? data)
    {
        return data is IconInfo;
    }

    public IDataTemplate ProvideValue(IServiceProvider serviceProvider) => this;
}