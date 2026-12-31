using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public interface IOutputFileService
{
    Task<Result<string>> SaveTempAsync(
        string content,
        string extension,
        string? fileName = null,
        bool emitUtf8Bom = false,
        CancellationToken cancellationToken = default);

    Result TryOpen(string filePath);
}
