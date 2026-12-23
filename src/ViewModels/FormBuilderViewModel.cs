using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Services;

namespace Formix.ViewModels;

public enum BuilderMode
{
    Preview,
    Query
}

public partial class FormBuilderViewModel(
    WindowPropsViewModel windowProps,
    IRunnerWindowService runnerWindowService) : ObservableObject
{
    public ObservableCollection<ComponentViewModel> Components { get; } = [];

    public WindowPropsViewModel WindowProps { get; } = windowProps;

    [ObservableProperty]
    public partial ComponentViewModel? SelectedComponent { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPreviewMode))]
    [NotifyPropertyChangedFor(nameof(IsQueryMode))]
    public partial BuilderMode Mode { get; set; } = BuilderMode.Preview;

    public bool IsPreviewMode => Mode == BuilderMode.Preview;

    public bool IsQueryMode => Mode == BuilderMode.Query;

    [ObservableProperty]
    public partial bool IsWindowTabSelected { get; set; }

    [RelayCommand]
    private void SelectPropertiesTab() => IsWindowTabSelected = false;

    [RelayCommand]
    private void SelectWindowTab() => IsWindowTabSelected = true;

    [RelayCommand]
    private Task RunAsync() =>
        runnerWindowService.ShowDialog(WindowProps, [.. Components.Select(c => c.Clone())]);

    [RelayCommand]
    private void AddText() => AddComponent(new TextComponentViewModel());

    [RelayCommand]
    private void AddTextInput() => AddComponent(new TextInputComponentViewModel());

    [RelayCommand]
    private void AddDateInput() => AddComponent(new DateInputComponentViewModel());

    [RelayCommand]
    private void AddCheckBox() => AddComponent(new CheckBoxComponentViewModel());

    [RelayCommand]
    private void AddGroup() => AddComponent(new GroupComponentViewModel());

    private void AddComponent(ComponentViewModel component)
    {
        if (SelectedComponent?.Children is { } selectedChildren)
        {
            component.Parent = SelectedComponent;
            selectedChildren.Add(component);
            SelectedComponent = component;
            return;
        }

        if (SelectedComponent is not null)
        {
            var targetCollection = SelectedComponent.Parent?.Children ?? Components;
            var index = targetCollection.IndexOf(SelectedComponent);

            if (index >= 0)
            {
                component.Parent = SelectedComponent.Parent;
                targetCollection.Insert(index + 1, component);
                SelectedComponent = component;
                return;
            }
        }

        Components.Add(component);
        SelectedComponent = component;
    }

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
