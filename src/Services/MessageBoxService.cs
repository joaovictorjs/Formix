using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;

namespace Formix.Services;

public sealed class MessageBoxService(IApplicationService applicationService) : IMessageBoxService
{
    public Task ShowSuccessAsync(string title, string message) =>
        ShowAsync(title, message, Icon.Success);

    public Task ShowErrorAsync(string title, string message) =>
        ShowAsync(title, message, Icon.Error);

    public Task ShowInfoAsync(string title, string message) =>
        ShowAsync(title, message, Icon.Info);

    private async Task ShowAsync(string title, string message, Icon icon)
    {
        var owner = GetOwnerWindow();

        var box = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
        {
            ContentTitle = title,
            ContentMessage = message,
            ButtonDefinitions = ButtonEnum.Ok,
            Icon = icon,
            WindowStartupLocation = owner is not null
                ? WindowStartupLocation.CenterOwner
                : WindowStartupLocation.CenterScreen
        });

        if (owner is not null)
        {
            await box.ShowWindowDialogAsync(owner);
            return;
        }

        await box.ShowAsync();
    }

    private Window? GetOwnerWindow()
    {
        if (!applicationService.IsClassicDesktopStyleApplicationLifetime(out var desktop))
        {
            return null;
        }

        return desktop.Windows.LastOrDefault(window => window.IsActive && window.IsVisible)
            ?? desktop.Windows.LastOrDefault(window => window.IsVisible)
            ?? desktop.MainWindow;
    }
}
