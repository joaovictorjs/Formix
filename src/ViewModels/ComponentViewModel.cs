using System;
using System.Collections.ObjectModel;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public abstract partial class ComponentViewModel : ObservableObject
{
    public Guid Id { get; init; } = Guid.NewGuid();

    [ObservableProperty]
    public partial string Name { get; set; }

    [ObservableProperty]
    public partial ComponentViewModel? Parent { get; set; }

    public ObservableCollection<ComponentViewModel>? Children { get; protected set; }

    [ObservableProperty]
    public partial string? Binding { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginLeft { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginRight { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginTop { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginBottom { get; set; }

    public Thickness Margin => new(MarginLeft, MarginTop, MarginRight, MarginBottom);

    public abstract ComponentViewModel Clone();

    protected void CopyBasePropertiesTo(ComponentViewModel target)
    {
        target.Name = Name;
        target.Binding = Binding;
        target.MarginLeft = MarginLeft;
        target.MarginRight = MarginRight;
        target.MarginTop = MarginTop;
        target.MarginBottom = MarginBottom;
    }
}
