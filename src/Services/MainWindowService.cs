using System;
using Formix.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Formix.Services;

public sealed class MainWindowService(IServiceProvider serviceProvider) : IMainWindowService
{
    public void ShowNewWindow()
    {
        var window = serviceProvider.GetRequiredService<MainWindow>();
        window.Show();
    }
}
