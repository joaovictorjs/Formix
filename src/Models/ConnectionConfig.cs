using Formix.Resources;

namespace Formix.Models;

public sealed class ConnectionConfig
{
    public const int MinPort = 1;
    public const int MaxPort = 65535;

    public string Host { get; }
    public int Port { get; }
    public string Database { get; }
    public string Username { get; }
    public string Password { get; }
    public bool KeepPassword { get; }

    private ConnectionConfig(
        string host,
        int port,
        string database,
        string username,
        string password,
        bool keepPassword)
    {
        Host = host;
        Port = port;
        Database = database;
        Username = username;
        Password = password;
        KeepPassword = keepPassword;
    }

    public static Result<ConnectionConfig> Create(
        string host,
        int? port,
        string database,
        string username,
        string password,
        bool keepPassword = false)
    {
        if (string.IsNullOrWhiteSpace(host))
        {
            return new Error(Strings.Connection_Error_HostRequired);
        }

        if (port is not { } validPort)
        {
            return new Error(Strings.Connection_Error_PortRequired);
        }

        if (validPort is < MinPort or > MaxPort)
        {
            return new Error(Strings.Connection_Error_InvalidPort);
        }

        return new ConnectionConfig(
            host.Trim(),
            validPort,
            database.Trim(),
            username.Trim(),
            password,
            keepPassword);
    }
}
