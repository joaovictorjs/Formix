using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class RunnerViewModel(
    WindowPropsViewModel windowProps,
    ObservableCollection<ComponentViewModel> components) : ObservableObject
{
    public WindowPropsViewModel WindowProps { get; } = windowProps;

    public ObservableCollection<ComponentViewModel> Components { get; } = components;
}
