using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class SpacingViewModel : NodeViewModel
{
    public SpacingViewModel()
    {
        Name = Strings.Spacing_DefaultName;
    }

    [ObservableProperty]
    public partial double Height { get; set; } = 8;
}
