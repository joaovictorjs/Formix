using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Formix.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    public ObservableCollection<NodeViewModel> Fields { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveFieldCommand))]
    public partial NodeViewModel? SelectedField { get; set; }

    [RelayCommand]
    private void AddTextField()
    {
        var field = new TextBlockViewModel();
        Fields.Add(field);
        SelectedField = field;
    }

    [RelayCommand]
    private void AddSpacing()
    {
        var field = new SpacingViewModel();
        Fields.Add(field);
        SelectedField = field;
    }

    [RelayCommand(CanExecute = nameof(CanRemoveField))]
    private void RemoveField()
    {
        if (SelectedField is null)
            return;

        Fields.Remove(SelectedField);
        SelectedField = null;
    }

    private bool CanRemoveField() => SelectedField is not null;
}
