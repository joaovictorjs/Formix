using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public interface IOutputStrategy
{
    OutputFormat Format { get; }

    Task<Result> GenerateAsync(
        OutputProps props,
        QueryResult result,
        string? title = null,
        CancellationToken cancellationToken = default);
}
