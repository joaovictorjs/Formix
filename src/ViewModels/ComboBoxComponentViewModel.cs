using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class ComboBoxComponentViewModel : InputComponentViewModel
{
    public ComboBoxComponentViewModel()
    {
        Name = Strings.CommandBar_ComboBox;
    }

    [ObservableProperty]
    public partial string? Label { get; set; } = Strings.CommandBar_ComboBox;

    [ObservableProperty]
    public partial string Placeholder { get; set; } = string.Empty;

    public ObservableCollection<ComboBoxOptionViewModel> Options { get; } = [];

    [ObservableProperty]
    public partial ComboBoxOptionViewModel? SelectedOption { get; set; }

    public override object? GetValue() => SelectedOption?.Value;

    [RelayCommand]
    private void AddOption()
    {
        Options.Add(new ComboBoxOptionViewModel());
    }

    [RelayCommand]
    private void RemoveOption(ComboBoxOptionViewModel option)
    {
        if (ReferenceEquals(SelectedOption, option))
        {
            SelectedOption = null;
        }

        Options.Remove(option);
    }

    public override ComponentViewModel Clone()
    {
        var clone = new ComboBoxComponentViewModel
        {
            Label = Label,
            Placeholder = Placeholder
        };

        foreach (var option in Options)
        {
            clone.Options.Add(option.Clone());
        }

        CopyBasePropertiesTo(clone);
        return clone;
    }
}
