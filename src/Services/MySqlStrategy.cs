using System.Data.Common;
using Formix.Models;
using Formix.Resources;
using MySqlConnector;

namespace Formix.Services;

public sealed class MySqlStrategy : DatabaseStrategyBase
{
    public override DatabaseProvider Provider => DatabaseProvider.MySql;

    protected override DbConnection CreateConnection(ConnectionProps props) =>
        new MySqlConnection(BuildConnectionString(props));

    protected override Error MapException(DbException exception, string defaultMessage, bool isQueryExecution)
    {
        if (exception is not MySqlException mysqlEx)
        {
            return new Error(defaultMessage, exception);
        }

        if (mysqlEx.ErrorCode is MySqlErrorCode.UnknownDatabase)
        {
            return new Error(Strings.Connection_Error_DatabaseNotFound, mysqlEx);
        }

        if (mysqlEx.ErrorCode is MySqlErrorCode.AccessDenied
            or MySqlErrorCode.DatabaseAccessDenied
            or MySqlErrorCode.PasswordNoMatch)
        {
            return new Error(Strings.Connection_Error_InvalidCredentials, mysqlEx);
        }

        if (mysqlEx.ErrorCode is MySqlErrorCode.UnableToConnectToHost
            || (!isQueryExecution && mysqlEx.ErrorCode is MySqlErrorCode.CommandTimeoutExpired)
            || IsUnreachableOrTimeout(mysqlEx))
        {
            return new Error(Strings.Connection_Error_ServerUnreachable, mysqlEx);
        }

        return new Error(
            isQueryExecution && !string.IsNullOrWhiteSpace(mysqlEx.Message)
                ? mysqlEx.Message
                : defaultMessage,
            mysqlEx);
    }

    private static string BuildConnectionString(ConnectionProps props)
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = props.Host.Trim(),
            Port = (uint)props.Port!.Value,
            Database = (props.Database ?? string.Empty).Trim(),
            UserID = (props.Username ?? string.Empty).Trim(),
            Password = props.Password ?? string.Empty,
            ConnectionTimeout = ConnectionTimeoutSeconds,
            Pooling = false
        };

        return builder.ConnectionString;
    }
}
