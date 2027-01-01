using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Mappers;
using Formix.Models;
using Formix.Resources;
using Formix.Services;

namespace Formix.ViewModels;

public partial class MainViewModel(
    FormBuilderViewModel formBuilderViewModel,
    IFileDialogService fileDialogService,
    IFormFileService formFileService,
    IMessageBoxService messageBoxService,
    IMainWindowService mainWindowService,
    IApplicationService applicationService) : ObservableObject
{
    public FormBuilderViewModel FormBuilderViewModel { get; } = formBuilderViewModel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowTitle))]
    public partial string? CurrentFilePath { get; set; }

    public string WindowTitle => string.IsNullOrWhiteSpace(CurrentFilePath)
        ? "Formix"
        : $"{Path.GetFileName(CurrentFilePath)} - Formix";

    public string VersionMenuHeader { get; } = string.Format(Strings.Menu_Help_Version, GetAppVersion());

    [RelayCommand]
    private void New() => mainWindowService.ShowNewWindow();

    [RelayCommand]
    private async Task OpenAsync(CancellationToken cancellationToken)
    {
        var initialDirectory = !string.IsNullOrWhiteSpace(CurrentFilePath)
            ? Path.GetDirectoryName(CurrentFilePath)
            : null;

        var filePath = await fileDialogService.OpenFormFileAsync(initialDirectory);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        var result = await formFileService.LoadAsync(filePath, cancellationToken);

        if (result is Error error)
        {
            await messageBoxService.ShowErrorAsync(Strings.Menu_File_Open, error.Message);
            return;
        }

        if (result is not FormDefinition form)
        {
            return;
        }

        FormMapper.Apply(FormBuilderViewModel, form);
        CurrentFilePath = filePath;
    }

    [RelayCommand]
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(CurrentFilePath))
        {
            await SaveAsCoreAsync(Strings.Menu_File_Save, cancellationToken);
            return;
        }

        await SaveToPathAsync(CurrentFilePath, Strings.Menu_File_Save, cancellationToken);
    }

    [RelayCommand]
    private Task SaveAsAsync(CancellationToken cancellationToken) =>
        SaveAsCoreAsync(Strings.Menu_File_SaveAs, cancellationToken);

    [RelayCommand]
    private void Exit() => applicationService.Shutdown();

    private async Task SaveAsCoreAsync(string errorTitle, CancellationToken cancellationToken)
    {
        var initialDirectory = !string.IsNullOrWhiteSpace(CurrentFilePath)
            ? Path.GetDirectoryName(CurrentFilePath)
            : null;

        var filePath = await fileDialogService.SaveFormFileAsync(GetSuggestedFileName(), initialDirectory);
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        await SaveToPathAsync(filePath, errorTitle, cancellationToken);
    }

    private async Task SaveToPathAsync(string filePath, string errorTitle, CancellationToken cancellationToken)
    {
        var form = FormMapper.ToModel(FormBuilderViewModel);
        var result = await formFileService.SaveAsync(filePath, form, cancellationToken);

        if (result is Error error)
        {
            await messageBoxService.ShowErrorAsync(errorTitle, error.Message);
            return;
        }

        CurrentFilePath = filePath;
    }

    private string GetSuggestedFileName()
    {
        if (!string.IsNullOrWhiteSpace(CurrentFilePath))
        {
            return Path.GetFileNameWithoutExtension(CurrentFilePath);
        }

        var title = FormBuilderViewModel.WindowProps.Title.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            return "form";
        }

        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string([.. title.Where(c => !invalidChars.Contains(c))]).Trim();
        return string.IsNullOrWhiteSpace(sanitized) ? "form" : sanitized;
    }

    private static string GetAppVersion()
    {
        var assembly = typeof(MainViewModel).Assembly;
        var informationalVersion = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion;

        if (!string.IsNullOrWhiteSpace(informationalVersion))
        {
            var plusIndex = informationalVersion.IndexOf('+');
            return plusIndex >= 0 ? informationalVersion[..plusIndex] : informationalVersion;
        }

        return assembly.GetName().Version?.ToString(3) ?? "0.0.0";
    }
}
