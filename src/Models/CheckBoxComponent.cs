namespace Formix.Models;

public sealed record CheckBoxComponent : InputComponent
{
    public string? Label { get; init; }
    public bool IsChecked { get; init; }
}
