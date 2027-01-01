using System.Collections.Generic;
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
    OutputProps output,
    ConnectionProps connection,
    string query,
    ObservableCollection<ComponentViewModel> components,
    IDatabaseService databaseService,
    IOutputService outputService,
    IMessageBoxService messageBoxService) : ObservableObject
{
    public RunnerViewModel(
        FormDefinition form,
        IDatabaseService databaseService,
        IOutputService outputService,
        IMessageBoxService messageBoxService)
        : this(
            FormMapper.ToViewModel(form.Window),
            form.Output ?? new OutputProps(),
            form.Connection ?? new ConnectionProps(),
            form.Query,
            ComponentMapper.ToViewModels(form.Components),
            databaseService,
            outputService,
            messageBoxService)
    {
    }

    public WindowPropsViewModel WindowProps { get; } = windowProps;

    public OutputProps Output { get; } = output;

    public ConnectionProps Connection { get; private set; } = connection;

    public string Query { get; } = query;

    public ObservableCollection<ComponentViewModel> Components { get; } = components;

    [ObservableProperty]
    public partial string Username { get; set; } = connection.Username ?? string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = connection.Password ?? string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCredentialsRequired))]
    public partial bool IsUsernameRequired { get; private set; } = string.IsNullOrWhiteSpace(connection.Username);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCredentialsRequired))]
    public partial bool IsPasswordRequired { get; private set; } = string.IsNullOrEmpty(connection.Password);

    public bool IsCredentialsRequired => IsUsernameRequired || IsPasswordRequired;

    [ObservableProperty]
    public partial bool IsTestingConnection { get; private set; }

    [ObservableProperty]
    public partial bool IsExecutingQuery { get; private set; }

    [RelayCommand]
    private async Task TestConnectionAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(Username))
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                Strings.Connection_Error_UsernameRequired);
            return;
        }

        if (IsPasswordRequired && string.IsNullOrEmpty(Password))
        {
            await messageBoxService.ShowErrorAsync(
                Strings.RightPanel_Connection_TestConnection,
                Strings.Connection_Error_PasswordRequired);
            return;
        }

        var props = Connection with
        {
            Username = Username.Trim(),
            Password = IsPasswordRequired ? Password : Connection.Password
        };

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

        Connection = props;
        IsUsernameRequired = false;
        IsPasswordRequired = false;
    }

    [RelayCommand]
    private async Task ExecuteQueryAsync(CancellationToken cancellationToken)
    {
        IsExecutingQuery = true;
        try
        {
            var parameters = CollectParameters(Components);
            var queryResult = await databaseService.ExecuteQueryAsync(
                Connection,
                Query,
                parameters,
                cancellationToken);

            if (queryResult is Error queryError)
            {
                IsExecutingQuery = false;
                await messageBoxService.ShowErrorAsync(
                    Strings.Runner_ExecuteQuery,
                    queryError.Message);
                return;
            }

            if (queryResult is not QueryResult result)
            {
                return;
            }

            var outputResult = await outputService.GenerateAsync(
                Output,
                result,
                WindowProps.Title,
                cancellationToken);

            if (outputResult is Error outputError)
            {
                IsExecutingQuery = false;
                await messageBoxService.ShowErrorAsync(
                    Strings.Runner_ExecuteQuery,
                    outputError.Message);
            }
        }
        finally
        {
            IsExecutingQuery = false;
        }
    }

    private static IEnumerable<QueryParameter> CollectParameters(IEnumerable<ComponentViewModel> components)
    {
        foreach (var component in components)
        {
            if (component is InputComponentViewModel input && !string.IsNullOrWhiteSpace(input.Binding))
            {
                yield return new QueryParameter(input.Binding, input.GetValue());
            }

            if (component.Children is { Count: > 0 } children)
            {
                foreach (var childParameter in CollectParameters(children))
                {
                    yield return childParameter;
                }
            }
        }
    }
}
