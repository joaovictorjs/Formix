using System.Collections.Generic;
using Formix.ViewModels;

namespace Formix.Services;

public interface IFormRunnerService
{
    void ShowDialog(WindowConfigurationViewModel configuration, IReadOnlyList<NodeViewModel> components);
}
