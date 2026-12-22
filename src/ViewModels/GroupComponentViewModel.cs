using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class GroupComponentViewModel : ComponentViewModel
{
    public GroupComponentViewModel()
    {
        Name = Strings.CommandBar_Group;
        Children = [];
    }

    [ObservableProperty]
    public partial Orientation Orientation { get; set; } = Orientation.Vertical;

    [ObservableProperty]
    public partial double Spacing { get; set; }
}
