using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Formix.Resources;

namespace Formix.Services;

public sealed class FileDialogService(IApplicationService applicationService) : IFileDialogService
{
    public const string FormixExtension = "formix";

    public async Task<string?> OpenFormFileAsync(string? initialDirectory = null)
    {
        var topLevel = GetTopLevel();
        if (topLevel is null || !topLevel.StorageProvider.CanOpen)
        {
            return null;
        }

        using var suggestedStartLocation = await GetStartLocationAsync(topLevel.StorageProvider, initialDirectory);

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = Strings.Dialog_OpenForm_Title,
            AllowMultiple = false,
            SuggestedStartLocation = suggestedStartLocation,
            FileTypeFilter = [CreateFormixFileType()]
        });

        if (files is not [var file])
        {
            return null;
        }

        using (file)
        {
            return file.TryGetLocalPath();
        }
    }

    public async Task<string?> SaveFormFileAsync(string? suggestedFileName = null, string? initialDirectory = null)
    {
        var topLevel = GetTopLevel();
        if (topLevel is null || !topLevel.StorageProvider.CanSave)
        {
            return null;
        }

        using var suggestedStartLocation = await GetStartLocationAsync(topLevel.StorageProvider, initialDirectory);

        using var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = Strings.Dialog_SaveForm_Title,
            DefaultExtension = FormixExtension,
            SuggestedFileName = suggestedFileName,
            SuggestedStartLocation = suggestedStartLocation,
            ShowOverwritePrompt = true,
            FileTypeChoices = [CreateFormixFileType()]
        });

        return file?.TryGetLocalPath();
    }

    private TopLevel? GetTopLevel()
    {
        if (!applicationService.IsClassicDesktopStyleApplicationLifetime(out var desktop)
            || desktop.MainWindow is not { } mainWindow)
        {
            return null;
        }

        return TopLevel.GetTopLevel(mainWindow);
    }

    private static Task<IStorageFolder?> GetStartLocationAsync(
        IStorageProvider storageProvider,
        string? initialDirectory)
    {
        if (string.IsNullOrWhiteSpace(initialDirectory) || !Directory.Exists(initialDirectory))
        {
            return Task.FromResult<IStorageFolder?>(null);
        }

        return storageProvider.TryGetFolderFromPathAsync(initialDirectory);
    }

    private static FilePickerFileType CreateFormixFileType() => new(Strings.Dialog_FormixFileType)
    {
        Patterns = [$"*.{FormixExtension}"],
        MimeTypes = ["application/json"]
    };
}
