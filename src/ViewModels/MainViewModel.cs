using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Services;

namespace Formix.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IFormRunnerService? _formRunnerService;

    public MainViewModel()
    {
    }

    public MainViewModel(IFormRunnerService formRunnerService)
    {
        _formRunnerService = formRunnerService;
    }

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    public ObservableCollection<NodeViewModel> Components { get; } = [];

    public WindowConfigurationViewModel WindowConfiguration { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveComponentCommand))]
    public partial NodeViewModel? SelectedComponent { get; set; }

    [RelayCommand]
    private void AddTextComponent()
    {
        var component = new TextBlockViewModel();
        Components.Add(component);
        SelectedComponent = component;
    }

    [RelayCommand]
    private void AddDateSelector()
    {
        var component = new DateSelectorViewModel();
        Components.Add(component);
        SelectedComponent = component;
    }

    [RelayCommand]
    private void AddTextInput()
    {
        var component = new TextInputViewModel();
        Components.Add(component);
        SelectedComponent = component;
    }

    [RelayCommand]
    private void AddSpacing()
    {
        var component = new SpacingViewModel();
        Components.Add(component);
        SelectedComponent = component;
    }

    [RelayCommand(CanExecute = nameof(CanRemoveComponent))]
    private void RemoveComponent()
    {
        if (SelectedComponent is null)
            return;

        Components.Remove(SelectedComponent);
        SelectedComponent = null;
    }

    private bool CanRemoveComponent() => SelectedComponent is not null;

    [RelayCommand]
    private void Play()
    {
        if (_formRunnerService is null)
            return;

        _formRunnerService.ShowDialog(WindowConfiguration, Components);
    }
}
