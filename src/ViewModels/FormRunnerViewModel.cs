using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class FormRunnerViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial WindowConfigurationViewModel WindowConfiguration { get; set; } = new();

    [ObservableProperty]
    public partial ObservableCollection<NodeViewModel> Components { get; set; } = [];

    public void Initialize(WindowConfigurationViewModel windowConfiguration, IReadOnlyList<NodeViewModel> components)
    {
        WindowConfiguration = windowConfiguration;
        Components = [.. components];
    }
}
