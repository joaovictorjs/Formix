using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public interface ICsvFileService
{
    Task<Result<string>> SaveTempAsync(
        string csv,
        string? fileName = null,
        CancellationToken cancellationToken = default);

    Result TryOpen(string filePath);
}
