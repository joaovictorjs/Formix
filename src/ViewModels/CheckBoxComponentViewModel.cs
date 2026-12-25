using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class CheckBoxComponentViewModel : InputComponentViewModel
{
    public CheckBoxComponentViewModel()
    {
        Name = Strings.CommandBar_Checkbox;
    }

    [ObservableProperty]
    public partial string? Label { get; set; } = Strings.CommandBar_Checkbox;

    [ObservableProperty]
    public partial bool IsChecked { get; set; }

    public override object? GetValue() => IsChecked;

    public override ComponentViewModel Clone()
    {
        var clone = new CheckBoxComponentViewModel
        {
            Label = Label,
            IsChecked = IsChecked
        };
        CopyBasePropertiesTo(clone);
        return clone;
    }
}
