using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public sealed class OutputService(IEnumerable<IOutputStrategy> strategies) : IOutputService
{
    private readonly Dictionary<OutputFormat, IOutputStrategy> _strategies =
        strategies.ToDictionary(strategy => strategy.Format);

    public Task<Result> GenerateAsync(
        OutputProps props,
        QueryResult result,
        string? title = null,
        CancellationToken cancellationToken = default) =>
        GetStrategy(props.Format).GenerateAsync(props, result, title, cancellationToken);

    private IOutputStrategy GetStrategy(OutputFormat format)
    {
        if (_strategies.TryGetValue(format, out var strategy))
        {
            return strategy;
        }

        throw new NotSupportedException($"Output format '{format}' is not supported.");
    }
}
