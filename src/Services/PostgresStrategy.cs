using System;
using System.Data.Common;
using Formix.Models;
using Formix.Resources;
using Npgsql;

namespace Formix.Services;

public sealed class PostgresStrategy : DatabaseStrategyBase
{
    public override DatabaseProvider Provider => DatabaseProvider.PostgreSql;

    protected override DbConnection CreateConnection(ConnectionProps props) =>
        new NpgsqlConnection(BuildConnectionString(props));

    protected override Error MapException(DbException exception, string defaultMessage, bool isQueryExecution) =>
        exception switch
        {
            PostgresException pgEx => MapPostgresException(
                pgEx,
                isQueryExecution && !string.IsNullOrWhiteSpace(pgEx.MessageText)
                    ? pgEx.MessageText
                    : defaultMessage),
            NpgsqlException npgsqlEx => MapNpgsqlException(npgsqlEx, defaultMessage),
            _ => new Error(defaultMessage, exception)
        };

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
}
