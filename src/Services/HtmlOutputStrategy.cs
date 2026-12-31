using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Formix.Models;
using Formix.Resources;
using Scriban;
using Scriban.Runtime;

namespace Formix.Services;

public sealed class HtmlOutputStrategy(IOutputFileService outputFileService) : IOutputStrategy
{
    private const string HtmlExtension = ".html";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    public OutputFormat Format => OutputFormat.Html;

    public async Task<Result> GenerateAsync(
        OutputProps props,
        QueryResult result,
        string? title = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(props.HtmlTemplate))
        {
            return new Error(Strings.Output_Error_EmptyHtmlTemplate);
        }

        var template = Template.Parse(props.HtmlTemplate);
        if (template.HasErrors)
        {
            var errorMessage = string.Join(Environment.NewLine, template.Messages.Select(m => m.ToString()));
            return new Error(
                string.IsNullOrWhiteSpace(errorMessage)
                    ? Strings.Output_Error_RenderHtmlFailed
                    : errorMessage);
        }

        string html;
        try
        {
            var reportData = JsonSerializer.Serialize(result, JsonOptions);

            var scriptObject = new ScriptObject
            {
                ["report_data"] = reportData,
                ["columns"] = result.Columns,
                ["rows"] = result.Rows,
                ["title"] = title ?? string.Empty,
                ["generated_at"] = DateTimeOffset.Now
            };

            var context = new TemplateContext
            {
                CancellationToken = cancellationToken
            };
            context.PushGlobal(scriptObject);

            html = await template.RenderAsync(context);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return new Error(Strings.Output_Error_RenderHtmlFailed, ex);
        }

        var saveResult = await outputFileService.SaveTempAsync(
            html,
            HtmlExtension,
            title,
            emitUtf8Bom: false,
            cancellationToken);
        if (saveResult is Error saveError)
        {
            return saveError;
        }

        if (saveResult is not string filePath)
        {
            return new Error(Strings.File_Error_SaveFailed);
        }

        return outputFileService.TryOpen(filePath);
    }
}
