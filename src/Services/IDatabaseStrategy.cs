using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public interface IDatabaseStrategy
{
    DatabaseProvider Provider { get; }

    Task<Result> TestConnectionAsync(ConnectionProps props, CancellationToken cancellationToken = default);

    Task<Result<CsvQueryResult>> ExecuteQueryAsync(
        ConnectionProps props,
        string query,
        IEnumerable<QueryParameter> parameters,
        CancellationToken cancellationToken = default);
}
