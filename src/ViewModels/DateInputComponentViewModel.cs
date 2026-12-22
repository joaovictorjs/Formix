using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class DateInputComponentViewModel : ComponentViewModel
{
    public DateInputComponentViewModel()
    {
        Name = Strings.CommandBar_DateInput;
    }

    [ObservableProperty]
    public partial string? Label { get; set; } = Strings.CommandBar_DateInput;

    public override ComponentViewModel Clone()
    {
        var clone = new DateInputComponentViewModel
        {
            Label = Label
        };
        CopyBasePropertiesTo(clone);
        return clone;
    }
}
