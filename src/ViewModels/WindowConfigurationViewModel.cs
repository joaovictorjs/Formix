using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class WindowConfigurationViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Title { get; set; } = "Formix";

    [ObservableProperty]
    public partial double Width { get; set; } = 600;

    [ObservableProperty]
    public partial double Height { get; set; } = 600;

    [ObservableProperty]
    public partial double LeftMargin { get; set; } = 32;

    [ObservableProperty]
    public partial double RightMargin { get; set; } = 32;

    [ObservableProperty]
    public partial double TopMargin { get; set; } = 32;

    [ObservableProperty]
    public partial double BottomMargin { get; set; } = 32;

    [ObservableProperty]
    public partial bool Resizable { get; set; }
}
