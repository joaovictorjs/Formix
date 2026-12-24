using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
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

        try
        {
            await using var connection = new NpgsqlConnection(builder.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            return new Success();
        }
        catch (PostgresException ex)
        {
            return MapPostgresException(ex);
        }
        catch (NpgsqlException ex)
        {
            return MapNpgsqlException(ex);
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

    private static Error MapPostgresException(PostgresException ex) => ex.SqlState switch
    {
        PostgresErrorCodes.InvalidCatalogName =>
            new Error(Strings.Connection_Error_DatabaseNotFound, ex),
        PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification =>
            new Error(Strings.Connection_Error_InvalidCredentials, ex),
        _ =>
            new Error(Strings.Connection_Error_Generic, ex)
    };

    private static Error MapNpgsqlException(NpgsqlException ex)
    {
        if (IsUnreachableOrTimeout(ex))
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, ex);
        }

        if (ex.Message.Contains("No password has been provided", StringComparison.OrdinalIgnoreCase))
        {
            return new Error(Strings.Connection_Error_InvalidCredentials, ex);
        }

        return new Error(Strings.Connection_Error_Generic, ex);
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
