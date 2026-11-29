using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class TextInputViewModel : NodeViewModel
{
    public TextInputViewModel()
    {
        Name = Strings.TextInput_DefaultName;
    }

    [ObservableProperty]
    public partial string Label { get; set; } = Strings.TextInput_DefaultLabel;

    [ObservableProperty]
    public partial string Placeholder { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Text { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SqlTarget { get; set; } = string.Empty;
}
