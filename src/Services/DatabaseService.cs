using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public sealed class DatabaseService(IEnumerable<IDatabaseStrategy> strategies) : IDatabaseService
{
    private readonly Dictionary<DatabaseProvider, IDatabaseStrategy> _strategies =
        strategies.ToDictionary(strategy => strategy.Provider);

    public Task<Result> TestConnectionAsync(ConnectionProps props, CancellationToken cancellationToken = default) =>
        GetStrategy(props.Provider).TestConnectionAsync(props, cancellationToken);

    public Task<Result<CsvQueryResult>> ExecuteQueryAsync(
        ConnectionProps props,
        string query,
        IEnumerable<QueryParameter> parameters,
        CancellationToken cancellationToken = default) =>
        GetStrategy(props.Provider).ExecuteQueryAsync(props, query, parameters, cancellationToken);

    private IDatabaseStrategy GetStrategy(DatabaseProvider provider)
    {
        if (_strategies.TryGetValue(provider, out var strategy))
        {
            return strategy;
        }

        throw new NotSupportedException($"Database provider '{provider}' is not supported.");
    }
}
