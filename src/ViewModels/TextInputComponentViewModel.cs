using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class TextInputComponentViewModel : ComponentViewModel
{
    public TextInputComponentViewModel()
    {
        Name = Strings.CommandBar_TextInput;
    }

    [ObservableProperty]
    public partial string? Label { get; set; } = Strings.CommandBar_TextInput;

    [ObservableProperty]
    public partial string Placeholder { get; set; } = string.Empty;
}
