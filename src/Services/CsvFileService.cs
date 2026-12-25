using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Formix.Models;
using Formix.Resources;

namespace Formix.Services;

public sealed class CsvFileService : ICsvFileService
{
    private const string TempFolderName = "Formix";
    private const string DefaultFileName = "export";
    private const string CsvExtension = ".csv";
    private const int MaxFileNameLength = 64;

    private static readonly UTF8Encoding Utf8WithBom = new(encoderShouldEmitUTF8Identifier: true);

    public async Task<Result<string>> SaveTempAsync(
        string csv,
        string? fileName = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(csv);

        string? filePath = null;

        try
        {
            var tempDirectory = Path.Combine(Path.GetTempPath(), TempFolderName);
            Directory.CreateDirectory(tempDirectory);

            var sanitizedName = SanitizeFileName(fileName);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            var uniqueSuffix = Guid.NewGuid().ToString("N")[..8];
            filePath = Path.Combine(tempDirectory, $"{sanitizedName}_{timestamp}_{uniqueSuffix}{CsvExtension}");

            await using var stream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true);

            await using var writer = new StreamWriter(stream, Utf8WithBom);
            await writer.WriteAsync(csv.AsMemory(), cancellationToken);
            await writer.FlushAsync(cancellationToken);

            return filePath;
        }
        catch (OperationCanceledException)
        {
            TryDeleteFile(filePath);
            throw;
        }
        catch (Exception ex)
        {
            TryDeleteFile(filePath);
            return new Error(Strings.File_Error_SaveFailed, ex);
        }
    }

    public Result TryOpen(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return new Error(Strings.File_Error_OpenFailed);
        }

        try
        {
            var fullPath = Path.GetFullPath(filePath);
            if (!File.Exists(fullPath))
            {
                return new Error(Strings.File_Error_OpenFailed);
            }

            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = fullPath,
                UseShellExecute = true
            });

            return new Success();
        }
        catch (Exception ex)
        {
            return new Error(Strings.File_Error_OpenFailed, ex);
        }
    }

    private static string SanitizeFileName(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return DefaultFileName;
        }

        var trimmed = fileName.Trim();
        if (trimmed.EndsWith(CsvExtension, StringComparison.OrdinalIgnoreCase))
        {
            trimmed = trimmed[..^CsvExtension.Length];
        }

        var invalidChars = Path.GetInvalidFileNameChars();
        var builder = new StringBuilder(trimmed.Length);

        foreach (var ch in trimmed)
        {
            if (Array.IndexOf(invalidChars, ch) >= 0 || char.IsControl(ch))
            {
                builder.Append('_');
            }
            else
            {
                builder.Append(ch);
            }
        }

        var sanitized = builder.ToString().Trim(' ', '.', '_');
        if (sanitized.Length == 0)
        {
            return DefaultFileName;
        }

        return sanitized.Length > MaxFileNameLength
            ? sanitized[..MaxFileNameLength].TrimEnd(' ', '.', '_')
            : sanitized;
    }

    private static void TryDeleteFile(string? filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            return;
        }

        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch
        {
            // Ignore cleanup errors.
        }
    }
}
