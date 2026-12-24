namespace Formix.Models;

public sealed record TextInputComponent : InputComponent
{
    public string? Label { get; init; }
    public string Placeholder { get; init; } = string.Empty;
}
