using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class MainViewModel(FormBuilderViewModel formBuilderViewModel) : ObservableObject
{
    public FormBuilderViewModel FormBuilderViewModel { get; } = formBuilderViewModel;
}
