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
    ConnectionProps connection,
    string query,
    ObservableCollection<ComponentViewModel> components,
    IDatabaseService databaseService,
    ICsvFileService csvFileService,
    IMessageBoxService messageBoxService) : ObservableObject
{
    public RunnerViewModel(
        FormDefinition form,
        IDatabaseService databaseService,
        ICsvFileService csvFileService,
        IMessageBoxService messageBoxService)
        : this(
            FormMapper.ToViewModel(form.Window),
            form.Connection ?? new ConnectionProps(),
            form.Query,
            ComponentMapper.ToViewModels(form.Components),
            databaseService,
            csvFileService,
            messageBoxService)
    {
    }

    public WindowPropsViewModel WindowProps { get; } = windowProps;

    public ConnectionProps Connection { get; private set; } = connection;

    public string Query { get; } = query;

    public ObservableCollection<ComponentViewModel> Components { get; } = components;

    [ObservableProperty]
    public partial string Password { get; set; } = connection.Password ?? string.Empty;

    [ObservableProperty]
    public partial bool IsPasswordRequired { get; private set; } = string.IsNullOrEmpty(connection.Password);

    [ObservableProperty]
    public partial bool IsTestingConnection { get; private set; }

    [ObservableProperty]
    public partial bool IsExecutingQuery { get; private set; }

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

            if (queryResult is not CsvQueryResult { Csv: var csv })
            {
                return;
            }

            var saveResult = await csvFileService.SaveTempAsync(
                csv,
                WindowProps.Title,
                cancellationToken);

            if (saveResult is Error saveError)
            {
                IsExecutingQuery = false;
                await messageBoxService.ShowErrorAsync(
                    Strings.Runner_ExecuteQuery,
                    saveError.Message);
                return;
            }

            if (saveResult is not string filePath)
            {
                return;
            }

            var openResult = csvFileService.TryOpen(filePath);
            if (openResult is Error openError)
            {
                IsExecutingQuery = false;
                await messageBoxService.ShowErrorAsync(
                    Strings.Runner_ExecuteQuery,
                    openError.Message);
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
