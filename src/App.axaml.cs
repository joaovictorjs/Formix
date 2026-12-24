using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Formix.Services;
using Formix.ViewModels;
using Formix.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Formix;

public partial class App : Application
{
    public IServiceProvider? Services { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        ConfigureServices(collection);
        Services = collection.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = Services.GetRequiredService<MainWindow>();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddTransient<MainViewModel>();
        services.AddTransient<MainWindow>();
        services.AddTransient<RunnerViewModel>();
        services.AddTransient<RunnerWindow>();
        services.AddSingleton<IApplicationService, ApplicationService>();
        services.AddSingleton<IFileDialogService, FileDialogService>();
        services.AddSingleton<IFormFileService, FormFileService>();
        services.AddSingleton<IRunnerWindowService, RunnerWindowService>();
        services.AddSingleton<IMessageBoxService, MessageBoxService>();
        services.AddSingleton<IPostgresService, PostgresService>();
        services.AddTransient<WindowPropsViewModel>();
        services.AddTransient<ConnectionViewModel>();
        services.AddTransient<CenterPanelViewModel>();
        services.AddTransient<RightPanelViewModel>();
        services.AddTransient<FormBuilderViewModel>();
        services.AddTransient<FormBuilderView>();
    }
}