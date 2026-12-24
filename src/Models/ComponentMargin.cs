namespace Formix.Models;

public sealed record ComponentMargin(
    double Left = 0,
    double Top = 0,
    double Right = 0,
    double Bottom = 0)
{
    public static ComponentMargin Zero { get; } = new();
}
