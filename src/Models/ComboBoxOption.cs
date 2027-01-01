namespace Formix.Models;

public sealed record ComboBoxOption
{
    public string Label { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
}
