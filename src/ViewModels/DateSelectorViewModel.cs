using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class DateSelectorViewModel : NodeViewModel
{
    public DateSelectorViewModel()
    {
        Name = Strings.DateSelector_DefaultName;
    }

    [ObservableProperty]
    public partial string Label { get; set; } = Strings.DateSelector_DefaultLabel;

    [ObservableProperty]
    public partial DateTime? SelectedDate { get; set; }

    [ObservableProperty]
    public partial string SqlTarget { get; set; } = string.Empty;
}
