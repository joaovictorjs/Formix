using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class FormBuilderViewModel : ObservableObject
{
    public ObservableCollection<ComponentViewModel> Components { get; } = [];
}
