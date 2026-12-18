using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class FormBuilderViewModel : ObservableObject
{
    public WindowComponentViewModel Window { get; } = new();
}
