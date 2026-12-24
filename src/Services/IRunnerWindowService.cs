using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Formix.Models;
using Formix.ViewModels;

namespace Formix.Services;

public interface IRunnerWindowService
{
    Task ShowDialog(WindowPropsViewModel windowProps, ObservableCollection<ComponentViewModel> components);
    void ShowMainWindow(FormDefinition form);
}
