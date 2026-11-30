using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class FormRunnerViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial WindowConfigurationViewModel WindowConfiguration { get; set; } = new();

    public void Initialize(WindowConfigurationViewModel windowConfiguration)
    {
        WindowConfiguration = windowConfiguration;
    }
}
