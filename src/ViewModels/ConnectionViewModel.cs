using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Models;
using Formix.Resources;
using Formix.Services;

namespace Formix.ViewModels;

public partial class ConnectionViewModel(
    IPostgresService postgresService,
    IMessageBoxService messageBoxService) : ObservableObject
{
    [ObservableProperty]
    public partial string Host { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int? Port { get; set; }

    [ObservableProperty]
    public partial string Database { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Username { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool KeepPassword { get; set; }

    [RelayCommand]
    private async Task TestConnectionAsync(CancellationToken cancellationToken)
    {
        var configResult = ConnectionConfig.Create(Host, Port, Database, Username, Password, KeepPassword);

        if (configResult is Error configError)
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                configError.Message);
            return;
        }

        if (configResult is not ConnectionConfig config)
        {
            return;
        }

        var result = await postgresService.TestConnectionAsync(config, cancellationToken);

        if (result is Error error)
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                error.Message);
            return;
        }

        await messageBoxService.ShowSuccessAsync(
            Strings.RightPanel_Connection_TestConnection,
            Strings.Connection_TestSuccess);
    }
}
