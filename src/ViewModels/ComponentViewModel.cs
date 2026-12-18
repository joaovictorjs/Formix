using System;
using System.Collections.ObjectModel;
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
}
