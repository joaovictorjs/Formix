using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Formix.Models;
using Formix.Resources;

namespace Formix.Services;

public abstract class DatabaseStrategyBase : IDatabaseStrategy
{
    protected const int ConnectionTimeoutSeconds = 5;

    public abstract DatabaseProvider Provider { get; }

    public async Task<Result> TestConnectionAsync(ConnectionProps props, CancellationToken cancellationToken = default)
    {
        if (ValidateConnectionProps(props) is Error validationError)
        {
            return validationError;
        }

        try
        {
            await using var connection = CreateConnection(props);
            await connection.OpenAsync(cancellationToken);
            return new Success();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException ex)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (TimeoutException ex)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (DbException ex)
        {
            return MapException(ex, Strings.Connection_Error_Generic, isQueryExecution: false);
        }
        catch (Exception ex)
        {
            return new Error(Strings.Connection_Error_Generic, ex);
        }
    }

    public async Task<Result<QueryResult>> ExecuteQueryAsync(
        ConnectionProps props,
        string query,
        IEnumerable<QueryParameter> parameters,
        CancellationToken cancellationToken = default)
    {
        if (ValidateConnectionProps(props) is Error validationError)
        {
            return validationError;
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            return new Error(Strings.Query_Error_Empty);
        }

        try
        {
            await using var connection = CreateConnection(props);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = query;
            AddParameters(command, parameters);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            return await ReadQueryResultAsync(reader, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException ex)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (TimeoutException ex)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (DbException ex)
        {
            return MapException(ex, Strings.Query_Error_Generic, isQueryExecution: true);
        }
        catch (Exception ex)
        {
            return new Error(Strings.Query_Error_Generic, ex);
        }
    }

    protected virtual Result ValidateConnectionProps(ConnectionProps props) => props.Validate();

    protected abstract DbConnection CreateConnection(ConnectionProps props);

    protected virtual void AddParameters(DbCommand command, IEnumerable<QueryParameter> parameters)
    {
        foreach (var parameter in parameters)
        {
            if (string.IsNullOrWhiteSpace(parameter.Name))
            {
                continue;
            }

            var name = NormalizeParameterName(parameter.Name);
            if (name.Length == 0)
            {
                continue;
            }

            var dbParameter = command.CreateParameter();
            dbParameter.ParameterName = name;
            dbParameter.Value = parameter.Value ?? DBNull.Value;
            command.Parameters.Add(dbParameter);
        }
    }

    protected virtual string NormalizeParameterName(string name)
    {
        var trimmed = name.Trim().TrimStart('@');
        return trimmed.Length == 0 ? string.Empty : "@" + trimmed;
    }

    protected abstract Error MapException(DbException exception, string defaultMessage, bool isQueryExecution);

    protected static bool IsUnreachableOrTimeout(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is SocketException or TimeoutException)
            {
                return true;
            }
        }

        return false;
    }

    private static async Task<QueryResult> ReadQueryResultAsync(DbDataReader reader, CancellationToken cancellationToken)
    {
        var fieldCount = reader.FieldCount;
        if (fieldCount == 0)
        {
            return new QueryResult([], []);
        }

        var columns = new string[fieldCount];
        for (var i = 0; i < fieldCount; i++)
        {
            columns[i] = reader.GetName(i);
        }

        var rows = new List<IReadOnlyList<object?>>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var row = new object?[fieldCount];
            for (var i = 0; i < fieldCount; i++)
            {
                row[i] = await reader.IsDBNullAsync(i, cancellationToken)
                    ? null
                    : reader.GetValue(i);
            }

            rows.Add(row);
        }

        return new QueryResult(columns, rows);
    }
}
