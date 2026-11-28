using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class TextBlockViewModel : NodeViewModel
{
    public TextBlockViewModel()
    {
        Name = "Texto";
    }

    [ObservableProperty]
    public partial string Text { get; set; } = "Texto";

    [ObservableProperty]
    public partial string TextColor { get; set; } = "Black";

    [ObservableProperty]
    public partial double FontSize { get; set; } = 14;
}
