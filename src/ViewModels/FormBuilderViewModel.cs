using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Services;

namespace Formix.ViewModels;

public partial class FormBuilderViewModel(
    WindowPropsViewModel windowProps,
    IRunnerWindowService runnerWindowService) : ObservableObject
{
    public ObservableCollection<ComponentViewModel> Components { get; } = [];

    public WindowPropsViewModel WindowProps { get; } = windowProps;

    [ObservableProperty]
    public partial ComponentViewModel? SelectedComponent { get; set; }

    [ObservableProperty]
    public partial bool IsWindowTabSelected { get; set; }

    [RelayCommand]
    private void SelectPropertiesTab() => IsWindowTabSelected = false;

    [RelayCommand]
    private void SelectWindowTab() => IsWindowTabSelected = true;

    [RelayCommand]
    private Task RunAsync() => runnerWindowService.ShowDialog(WindowProps);

    [RelayCommand]
    private void AddText() => Components.Add(new TextComponentViewModel());

    [RelayCommand]
    private void AddTextInput() => Components.Add(new TextInputComponentViewModel());

    [RelayCommand]
    private void AddDateInput() => Components.Add(new DateInputComponentViewModel());

    [RelayCommand]
    private void AddCheckBox() => Components.Add(new CheckBoxComponentViewModel());

    [RelayCommand]
    private void RemoveComponent(ComponentViewModel component)
    {
        if (component.Parent?.Children is { } parentChildren)
        {
            parentChildren.Remove(component);
        }
        else
        {
            Components.Remove(component);
        }

        if (IsSameOrDescendant(SelectedComponent, component))
        {
            SelectedComponent = null;
        }
    }

    private static bool IsSameOrDescendant(ComponentViewModel? candidate, ComponentViewModel ancestor)
    {
        for (var current = candidate; current is not null; current = current.Parent)
        {
            if (ReferenceEquals(current, ancestor))
            {
                return true;
            }
        }

        return false;
    }
}
