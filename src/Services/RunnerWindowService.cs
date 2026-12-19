using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Formix.ViewModels;
using Formix.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Formix.Services;

public sealed class RunnerWindowService(IServiceProvider serviceProvider) : IRunnerWindowService
{
    public Task ShowDialog(WindowPropsViewModel windowProps)
    {
        var viewModel = ActivatorUtilities.CreateInstance<RunnerViewModel>(serviceProvider, windowProps);
        var window = ActivatorUtilities.CreateInstance<RunnerWindow>(serviceProvider, viewModel);

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } owner })
        {
            return window.ShowDialog(owner);
        }

        throw new InvalidOperationException("Cannot show RunnerWindow dialog without an active MainWindow.");
    }
}
