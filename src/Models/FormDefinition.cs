using System.Collections.Generic;

namespace Formix.Models;

public sealed record FormDefinition
{
    public WindowProps Window { get; init; } = new();
    public OutputProps Output { get; init; } = new();
    public ConnectionProps Connection { get; init; } = new();
    public string Query { get; init; } = string.Empty;
    public IReadOnlyList<Component> Components { get; init; } = [];
}
