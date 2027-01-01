using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Mappers;
using Formix.Resources;
using Formix.Services;

namespace Formix.ViewModels;

public partial class FormBuilderViewModel : ObservableObject
{
    private readonly IRunnerWindowService _runnerWindowService;

    public FormBuilderViewModel(
        WindowPropsViewModel windowProps,
        OutputPropsViewModel outputProps,
        ConnectionViewModel connection,
        CenterPanelViewModel centerPanel,
        RightPanelViewModel rightPanel,
        IRunnerWindowService runnerWindowService)
    {
        WindowProps = windowProps;
        OutputProps = outputProps;
        Connection = connection;
        CenterPanel = centerPanel;
        RightPanel = rightPanel;
        _runnerWindowService = runnerWindowService;

        OutputProps.PropertyChanged += OnOutputPropsPropertyChanged;
    }

    public ObservableCollection<ComponentViewModel> Components { get; } = [];

    public WindowPropsViewModel WindowProps { get; }

    public OutputPropsViewModel OutputProps { get; }

    public ConnectionViewModel Connection { get; }

    public CenterPanelViewModel CenterPanel { get; }

    public RightPanelViewModel RightPanel { get; }

    [ObservableProperty]
    public partial ComponentViewModel? SelectedComponent { get; set; }

    [ObservableProperty]
    public partial string Query { get; set; } = Strings.Query_Default;

    private void OnOutputPropsPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(OutputPropsViewModel.Format)
            && !OutputProps.IsHtmlFormat
            && CenterPanel.IsHtmlMode)
        {
            CenterPanel.Mode = CenterPanelMode.Preview;
        }
    }

    [RelayCommand]
    private Task RunAsync() =>
        _runnerWindowService.ShowDialog(
            WindowProps,
            FormMapper.ToModel(OutputProps),
            Connection.ToConnectionProps(),
            Query,
            [.. Components.Select(c => c.Clone())]);

    [RelayCommand]
    private void AddText() => AddComponent(new TextComponentViewModel());

    [RelayCommand]
    private void AddTextInput() => AddComponent(new TextInputComponentViewModel());

    [RelayCommand]
    private void AddDateInput() => AddComponent(new DateInputComponentViewModel());

    [RelayCommand]
    private void AddComboBox() => AddComponent(new ComboBoxComponentViewModel());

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
