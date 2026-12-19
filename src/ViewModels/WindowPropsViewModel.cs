using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class WindowPropsViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Title { get; set; } = "Formix";

    [ObservableProperty]
    public partial double Width { get; set; } = 450;

    [ObservableProperty]
    public partial double Height { get; set; } = 450;

    [ObservableProperty]
    public partial bool Resizable { get; set; } = false;
}
