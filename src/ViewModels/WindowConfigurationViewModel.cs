using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class WindowConfigurationViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Title { get; set; } = "Formix";

    [ObservableProperty]
    public partial bool Resizable { get; set; }
}
