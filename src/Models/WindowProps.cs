namespace Formix.Models;

public sealed record WindowProps
{
    public string Title { get; init; } = "Formix";
    public double Width { get; init; } = 450;
    public double Height { get; init; } = 450;
    public bool Resizable { get; init; }
}
