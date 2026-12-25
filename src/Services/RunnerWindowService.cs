using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using Formix.Models;
using Formix.ViewModels;
using Formix.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Formix.Services;

public sealed class RunnerWindowService(
    IServiceProvider serviceProvider,
    IApplicationService applicationService) : IRunnerWindowService
{
    public Task ShowDialog(
        WindowPropsViewModel windowProps,
        ConnectionProps connection,
        string query,
        ObservableCollection<ComponentViewModel> components)
    {
        var viewModel = ActivatorUtilities.CreateInstance<RunnerViewModel>(
            serviceProvider,
            windowProps,
            connection,
            query,
            components);
        var window = ActivatorUtilities.CreateInstance<RunnerWindow>(serviceProvider, viewModel);

        if (applicationService.IsClassicDesktopStyleApplicationLifetime(out var desktop)
            && desktop.MainWindow is { } owner)
        {
            window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            return window.ShowDialog(owner);
        }

        throw new InvalidOperationException("Cannot show RunnerWindow dialog without an active MainWindow.");
    }

    public void ShowMainWindow(FormDefinition form)
    {
        var viewModel = ActivatorUtilities.CreateInstance<RunnerViewModel>(serviceProvider, form);
        var window = ActivatorUtilities.CreateInstance<RunnerWindow>(serviceProvider, viewModel);

        if (applicationService.IsClassicDesktopStyleApplicationLifetime(out var desktop))
        {
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            desktop.MainWindow = window;
            window.Show();
            return;
        }

        throw new InvalidOperationException("Cannot show RunnerWindow without a classic desktop application lifetime.");
    }
}
