using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Models;
using Formix.Resources;
using Formix.Services;

namespace Formix.ViewModels;

public partial class ConnectionViewModel(
    IDatabaseService databaseService,
    IMessageBoxService messageBoxService) : ObservableObject
{
    public static IReadOnlyList<DatabaseProvider> AvailableProviders { get; } =
    [
        DatabaseProvider.PostgreSql,
        DatabaseProvider.MySql,
        DatabaseProvider.SqlServer
    ];

    [ObservableProperty]
    public partial DatabaseProvider Provider { get; set; } = DatabaseProvider.PostgreSql;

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
    public partial bool KeepUsername { get; set; }

    [ObservableProperty]
    public partial bool KeepPassword { get; set; }

    [ObservableProperty]
    public partial bool IsTestingConnection { get; private set; }

    public ConnectionProps ToConnectionProps() => new()
    {
        Provider = Provider,
        Host = Host.Trim(),
        Port = Port,
        Database = Database.Trim(),
        Username = Username.Trim(),
        Password = Password
    };

    [RelayCommand]
    private async Task TestConnectionAsync(CancellationToken cancellationToken)
    {
        var props = ToConnectionProps();

        if (props.Validate() is Error validationError)
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                validationError.Message);
            return;
        }

        Result result;
        IsTestingConnection = true;
        try
        {
            result = await databaseService.TestConnectionAsync(props, cancellationToken);
        }
        finally
        {
            IsTestingConnection = false;
        }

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
