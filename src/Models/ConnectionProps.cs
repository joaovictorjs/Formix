using System.Text.Json.Serialization;
using Formix.Resources;

namespace Formix.Models;

public sealed record ConnectionProps
{
    public const int MinPort = 1;
    public const int MaxPort = 65535;

    public DatabaseProvider Provider { get; init; } = DatabaseProvider.PostgreSql;
    public string Host { get; init; } = string.Empty;
    public int? Port { get; init; }
    public string Database { get; init; } = string.Empty;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Username { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Password { get; init; }

    public Result Validate()
    {
        if (string.IsNullOrWhiteSpace(Host))
        {
            return new Error(Strings.Connection_Error_HostRequired);
        }

        if (Port is not { } validPort)
        {
            return new Error(Strings.Connection_Error_PortRequired);
        }

        if (validPort is < MinPort or > MaxPort)
        {
            return new Error(Strings.Connection_Error_InvalidPort);
        }

        return new Success();
    }
}
