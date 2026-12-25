using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class DateInputComponentViewModel : InputComponentViewModel
{
    public DateInputComponentViewModel()
    {
        Name = Strings.CommandBar_DateInput;
    }

    [ObservableProperty]
    public partial string? Label { get; set; } = Strings.CommandBar_DateInput;

    [ObservableProperty]
    public partial DateTime? SelectedDate { get; set; }

    public override object? GetValue() => SelectedDate;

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
