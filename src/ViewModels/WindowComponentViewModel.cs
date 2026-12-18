using System.Collections.ObjectModel;

namespace Formix.ViewModels;

public partial class WindowComponentViewModel : ComponentViewModel
{
    public ObservableCollection<ComponentViewModel> Children { get; } = [];
}
