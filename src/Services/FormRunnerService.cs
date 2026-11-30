using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Formix.ViewModels;
using Formix.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Formix.Services;

public class FormRunnerService : IFormRunnerService
{
    private readonly IServiceProvider _serviceProvider;

    public FormRunnerService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void ShowDialog(WindowConfigurationViewModel configuration, IReadOnlyList<NodeViewModel> components)
    {
        var viewModel = _serviceProvider.GetRequiredService<FormRunnerViewModel>();
        viewModel.Initialize(configuration, components);

        var window = ActivatorUtilities.CreateInstance<FormRunnerWindow>(_serviceProvider, viewModel);

        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop ||
            desktop.MainWindow is not { } owner)
        {
            throw new InvalidOperationException("No desktop main window is available to host the dialog.");
        }

        window.ShowDialog(owner);
    }
}
