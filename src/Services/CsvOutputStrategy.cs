using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CsvHelper;
using Formix.Models;
using Formix.Resources;

namespace Formix.Services;

public sealed class CsvOutputStrategy(IOutputFileService outputFileService) : IOutputStrategy
{
    private const string CsvExtension = ".csv";

    public OutputFormat Format => OutputFormat.Csv;

    public async Task<Result> GenerateAsync(
        OutputProps props,
        QueryResult result,
        string? title = null,
        CancellationToken cancellationToken = default)
    {
        string csv;
        try
        {
            csv = await FormatAsCsvAsync(result, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return new Error(Strings.File_Error_SaveFailed, ex);
        }

        var saveResult = await outputFileService.SaveTempAsync(
            csv,
            CsvExtension,
            title,
            emitUtf8Bom: true,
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

    private static async Task<string> FormatAsCsvAsync(QueryResult result, CancellationToken cancellationToken)
    {
        if (result.Columns.Count == 0)
        {
            return string.Empty;
        }

        await using var writer = new StringWriter(CultureInfo.InvariantCulture);
        await using var csv = CsvWriter.Create(
            writer,
            new CsvWriterOptions { FormatProvider = CultureInfo.InvariantCulture },
            leaveOpen: true);

        foreach (var column in result.Columns)
        {
            csv.WriteField(column);
        }

        await csv.EndRecordAsync(cancellationToken);

        foreach (var row in result.Rows)
        {
            foreach (var value in row)
            {
                csv.WriteField(value ?? string.Empty);
            }

            await csv.EndRecordAsync(cancellationToken);
        }

        await csv.FlushAsync(cancellationToken);
        return writer.ToString();
    }
}
