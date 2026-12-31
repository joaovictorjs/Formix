using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Formix.Models;
using Formix.Resources;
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
            var startupFilePath = GetStartupFilePath(desktop.Args);
            if (startupFilePath is not null)
            {
                desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                Dispatcher.UIThread.Post(() => _ = OpenStartupFormAsync(desktop, startupFilePath));
            }
            else
            {
                desktop.ShutdownMode = ShutdownMode.OnLastWindowClose;
                desktop.MainWindow = Services.GetRequiredService<MainWindow>();
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    private async Task OpenStartupFormAsync(IClassicDesktopStyleApplicationLifetime desktop, string filePath)
    {
        if (Services is null)
        {
            desktop.Shutdown(1);
            return;
        }

        var formFileService = Services.GetRequiredService<IFormFileService>();
        var runnerWindowService = Services.GetRequiredService<IRunnerWindowService>();
        var messageBoxService = Services.GetRequiredService<IMessageBoxService>();

        try
        {
            var result = await formFileService.LoadAsync(filePath);

            if (result is Error error)
            {
                await messageBoxService.ShowErrorAsync(Strings.Dialog_OpenForm_Title, error.Message);
                desktop.Shutdown(1);
                return;
            }

            if (result is FormDefinition form)
            {
                runnerWindowService.ShowMainWindow(form);
                desktop.ShutdownMode = ShutdownMode.OnLastWindowClose;
                return;
            }

            desktop.Shutdown(1);
        }
        catch (Exception)
        {
            try
            {
                await messageBoxService.ShowErrorAsync(Strings.Dialog_OpenForm_Title, Strings.File_Error_OpenFailed);
            }
            finally
            {
                desktop.Shutdown(1);
            }
        }
    }

    internal static string? GetStartupFilePath(string[]? args)
    {
        if (args is null or [])
        {
            return null;
        }

        var acceptOptionsAsPaths = false;
        foreach (var arg in args)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                continue;
            }

            if (!acceptOptionsAsPaths && arg == "--")
            {
                acceptOptionsAsPaths = true;
                continue;
            }

            if (!acceptOptionsAsPaths && arg.StartsWith('-'))
            {
                continue;
            }

            return arg;
        }

        return null;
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
        services.AddSingleton<IOutputFileService, OutputFileService>();
        services.AddSingleton<IMainWindowService, MainWindowService>();
        services.AddSingleton<IRunnerWindowService, RunnerWindowService>();
        services.AddSingleton<IMessageBoxService, MessageBoxService>();
        services.AddSingleton<IDatabaseStrategy, PostgresStrategy>();
        services.AddSingleton<IDatabaseStrategy, MySqlStrategy>();
        services.AddSingleton<IDatabaseStrategy, SqlServerStrategy>();
        services.AddSingleton<IDatabaseService, DatabaseService>();
        services.AddSingleton<IOutputStrategy, CsvOutputStrategy>();
        services.AddSingleton<IOutputStrategy, HtmlOutputStrategy>();
        services.AddSingleton<IOutputService, OutputService>();
        services.AddTransient<WindowPropsViewModel>();
        services.AddTransient<OutputPropsViewModel>();
        services.AddTransient<ConnectionViewModel>();
        services.AddTransient<CenterPanelViewModel>();
        services.AddTransient<RightPanelViewModel>();
        services.AddTransient<FormBuilderViewModel>();
        services.AddTransient<FormBuilderView>();
    }
}