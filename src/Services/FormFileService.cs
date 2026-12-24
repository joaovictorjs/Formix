using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Formix.Models;
using Formix.Resources;

namespace Formix.Services;

public sealed class FormFileService : IFormFileService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        }
    };

    public async Task<Result<FormDefinition>> LoadAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true);

            var form = await JsonSerializer.DeserializeAsync<FormDefinition>(stream, SerializerOptions, cancellationToken);
            if (form is null)
            {
                return new Error(Strings.File_Error_InvalidFormat);
            }

            return form;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (JsonException ex)
        {
            return new Error(Strings.File_Error_InvalidFormat, ex);
        }
        catch (NotSupportedException ex)
        {
            return new Error(Strings.File_Error_InvalidFormat, ex);
        }
        catch (Exception ex)
        {
            return new Error(Strings.File_Error_OpenFailed, ex);
        }
    }

    public async Task<Result> SaveAsync(
        string filePath,
        FormDefinition form,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(form, SerializerOptions);
            await File.WriteAllBytesAsync(filePath, jsonBytes, cancellationToken);
            return new Success();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return new Error(Strings.File_Error_SaveFailed, ex);
        }
    }
}
