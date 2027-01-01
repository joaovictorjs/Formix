using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class ComboBoxOptionViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Label { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Value { get; set; } = string.Empty;

    public ComboBoxOptionViewModel Clone() => new()
    {
        Label = Label,
        Value = Value
    };
}
