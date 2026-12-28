using System.Data.Common;
using Formix.Models;
using Formix.Resources;
using Microsoft.Data.SqlClient;

namespace Formix.Services;

public sealed class SqlServerStrategy : DatabaseStrategyBase
{
    public override DatabaseProvider Provider => DatabaseProvider.SqlServer;

    protected override DbConnection CreateConnection(ConnectionProps props) =>
        new SqlConnection(BuildConnectionString(props));

    protected override Error MapException(DbException exception, string defaultMessage, bool isQueryExecution)
    {
        if (exception is not SqlException sqlEx)
        {
            return new Error(defaultMessage, exception);
        }

        return sqlEx.Number switch
        {
            4060 => new Error(Strings.Connection_Error_DatabaseNotFound, sqlEx),
            18452 or 18456 or 18487 or 18488 => new Error(Strings.Connection_Error_InvalidCredentials, sqlEx),
            -2 when !isQueryExecution => new Error(Strings.Connection_Error_ServerUnreachable, sqlEx),
            -1 or 2 or 53 or 10060 or 10061 or 11001 => new Error(Strings.Connection_Error_ServerUnreachable, sqlEx),
            _ when IsUnreachableOrTimeout(sqlEx) => new Error(Strings.Connection_Error_ServerUnreachable, sqlEx),
            _ => new Error(
                isQueryExecution && !string.IsNullOrWhiteSpace(sqlEx.Message)
                    ? sqlEx.Message
                    : defaultMessage,
                sqlEx)
        };
    }

    private static string BuildConnectionString(ConnectionProps props)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = $"{props.Host.Trim()},{props.Port!.Value}",
            InitialCatalog = (props.Database ?? string.Empty).Trim(),
            UserID = (props.Username ?? string.Empty).Trim(),
            Password = props.Password ?? string.Empty,
            ConnectTimeout = ConnectionTimeoutSeconds,
            Pooling = false,
            TrustServerCertificate = true
        };

        return builder.ConnectionString;
    }
}
