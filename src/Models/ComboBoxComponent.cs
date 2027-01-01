using System.Collections.Generic;

namespace Formix.Models;

public sealed record ComboBoxComponent : InputComponent
{
    public string? Label { get; init; }
    public string Placeholder { get; init; } = string.Empty;
    public IReadOnlyList<ComboBoxOption> Options { get; init; } = [];
}
