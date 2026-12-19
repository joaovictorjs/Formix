using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Formix.ViewModels;

public partial class FormBuilderViewModel(WindowPropsViewModel windowProps) : ObservableObject
{
    public ObservableCollection<ComponentViewModel> Components { get; } = [];

    public WindowPropsViewModel WindowProps { get; } = windowProps;

    [ObservableProperty]
    public partial bool IsWindowTabSelected { get; set; }

    [RelayCommand]
    private void SelectPropertiesTab() => IsWindowTabSelected = false;

    [RelayCommand]
    private void SelectWindowTab() => IsWindowTabSelected = true;
}
