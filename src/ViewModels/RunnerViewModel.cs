using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Formix.Mappers;
using Formix.Models;
using Formix.Resources;
using Formix.Services;

namespace Formix.ViewModels;

public partial class RunnerViewModel(
    WindowPropsViewModel windowProps,
    ConnectionProps connection,
    ObservableCollection<ComponentViewModel> components,
    IPostgresService postgresService,
    IMessageBoxService messageBoxService) : ObservableObject
{
    public RunnerViewModel(
        FormDefinition form,
        IPostgresService postgresService,
        IMessageBoxService messageBoxService)
        : this(
            FormMapper.ToViewModel(form.Window),
            form.Connection ?? new ConnectionProps(),
            ComponentMapper.ToViewModels(form.Components),
            postgresService,
            messageBoxService)
    {
    }

    public WindowPropsViewModel WindowProps { get; } = windowProps;

    public ConnectionProps Connection { get; private set; } = connection;

    public ObservableCollection<ComponentViewModel> Components { get; } = components;

    [ObservableProperty]
    public partial string Password { get; set; } = connection.Password ?? string.Empty;

    [ObservableProperty]
    public partial bool IsPasswordRequired { get; private set; } = string.IsNullOrEmpty(connection.Password);

    [RelayCommand]
    private async Task TestConnectionAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(Password))
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                Strings.Connection_Error_PasswordRequired);
            return;
        }

        var props = Connection with { Password = Password };

        if (props.Validate() is Error validationError)
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                validationError.Message);
            return;
        }

        var result = await postgresService.TestConnectionAsync(props, cancellationToken);

        if (result is Error error)
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                error.Message);
            return;
        }

        Connection = props;
        IsPasswordRequired = false;
    }
}
