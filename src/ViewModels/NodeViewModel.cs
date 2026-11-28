using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public abstract partial class NodeViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;
}
