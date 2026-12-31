namespace Formix.Models;

public sealed record OutputProps
{
    public OutputFormat Format { get; init; } = OutputFormat.Csv;
    public string HtmlTemplate { get; init; } = string.Empty;
}
