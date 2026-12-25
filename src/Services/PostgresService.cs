using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using CsvHelper;
using Formix.Models;
using Formix.Resources;
using Npgsql;

namespace Formix.Services;

public sealed class PostgresService : IPostgresService
{
    private const int ConnectionTimeoutSeconds = 5;

    public async Task<Result> TestConnectionAsync(ConnectionProps props, CancellationToken cancellationToken = default)
    {
        if (props.Validate() is Error validationError)
        {
            return validationError;
        }

        try
        {
            await using var connection = new NpgsqlConnection(BuildConnectionString(props));
            await connection.OpenAsync(cancellationToken);
            return new Success();
        }
        catch (PostgresException ex)
        {
            return MapPostgresException(ex, Strings.Connection_Error_Generic);
        }
        catch (NpgsqlException ex)
        {
            return MapNpgsqlException(ex, Strings.Connection_Error_Generic);
        }
        catch (TimeoutException ex)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (OperationCanceledException)
        {
            throw;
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
        if (props.Validate() is Error validationError)
        {
            return validationError;
        }

        if (string.IsNullOrWhiteSpace(query))
        {
            return new Error(Strings.Query_Error_Empty);
        }

        try
        {
            await using var connection = new NpgsqlConnection(BuildConnectionString(props));
            await connection.OpenAsync(cancellationToken);

            await using var command = new NpgsqlCommand(query, connection);
            AddParameters(command, parameters);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var csv = await ReadAsCsvAsync(reader, cancellationToken);

            return new QueryResult(csv);
        }
        catch (PostgresException ex)
        {
            return MapPostgresException(
                ex,
                string.IsNullOrWhiteSpace(ex.MessageText) ? Strings.Query_Error_Generic : ex.MessageText);
        }
        catch (NpgsqlException ex)
        {
            return MapNpgsqlException(ex, Strings.Query_Error_Generic);
        }
        catch (TimeoutException ex)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return new Error(Strings.Query_Error_Generic, ex);
        }
    }

    private static string BuildConnectionString(ConnectionProps props)
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = props.Host.Trim(),
            Port = props.Port!.Value,
            Database = (props.Database ?? string.Empty).Trim(),
            Username = (props.Username ?? string.Empty).Trim(),
            Password = props.Password ?? string.Empty,
            Timeout = ConnectionTimeoutSeconds,
            Pooling = false
        };

        return builder.ConnectionString;
    }

    private static void AddParameters(NpgsqlCommand command, IEnumerable<QueryParameter> parameters)
    {
        foreach (var parameter in parameters)
        {
            if (string.IsNullOrWhiteSpace(parameter.Name))
            {
                continue;
            }

            var name = parameter.Name.Trim().TrimStart('@');
            if (name.Length == 0)
            {
                continue;
            }

            command.Parameters.AddWithValue(name, parameter.Value ?? DBNull.Value);
        }
    }

    private static async Task<string> ReadAsCsvAsync(NpgsqlDataReader reader, CancellationToken cancellationToken)
    {
        var fieldCount = reader.FieldCount;
        if (fieldCount == 0)
        {
            return string.Empty;
        }

        await using var writer = new StringWriter(CultureInfo.InvariantCulture);
        await using var csv = CsvWriter.Create(
            writer,
            new CsvWriterOptions { FormatProvider = CultureInfo.InvariantCulture },
            leaveOpen: true);

        for (var i = 0; i < fieldCount; i++)
        {
            csv.WriteField(reader.GetName(i));
        }

        await csv.EndRecordAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            for (var i = 0; i < fieldCount; i++)
            {
                if (await reader.IsDBNullAsync(i, cancellationToken))
                {
                    csv.WriteField(string.Empty);
                }
                else
                {
                    csv.WriteField(reader.GetValue(i));
                }
            }

            await csv.EndRecordAsync(cancellationToken);
        }

        await csv.FlushAsync(cancellationToken);
        return writer.ToString();
    }

    private static Error MapPostgresException(PostgresException ex, string defaultMessage) => ex.SqlState switch
    {
        PostgresErrorCodes.InvalidCatalogName =>
            new Error(Strings.Connection_Error_DatabaseNotFound, ex),
        PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification =>
            new Error(Strings.Connection_Error_InvalidCredentials, ex),
        _ =>
            new Error(defaultMessage, ex)
    };

    private static Error MapNpgsqlException(NpgsqlException ex, string defaultMessage)
    {
        if (IsUnreachableOrTimeout(ex))
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }

        if (ex.Message.Contains("No password has been provided", StringComparison.OrdinalIgnoreCase))
        {
            return new Error(Strings.Connection_Error_InvalidCredentials, ex);
        }

        return new Error(defaultMessage, ex);
    }

    private static bool IsUnreachableOrTimeout(Exception exception)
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
}
