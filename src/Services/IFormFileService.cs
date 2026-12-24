using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public interface IFormFileService
{
    Task<Result<FormDefinition>> LoadAsync(string filePath, CancellationToken cancellationToken = default);
    Task<Result> SaveAsync(string filePath, FormDefinition form, CancellationToken cancellationToken = default);
}
