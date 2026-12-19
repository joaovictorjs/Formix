using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class RunnerViewModel(WindowPropsViewModel windowProps) : ObservableObject
{
    public WindowPropsViewModel WindowProps { get; } = windowProps;
}
