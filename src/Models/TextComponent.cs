namespace Formix.Models;

public sealed record TextComponent : Component
{
    public string Text { get; init; } = string.Empty;
    public double FontSize { get; init; } = 14;
    public TextAlignment Alignment { get; init; } = TextAlignment.Left;
    public FontWeight FontWeight { get; init; } = FontWeight.Normal;
}
