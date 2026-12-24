using System.Threading.Tasks;

namespace Formix.Services;

public interface IFileDialogService
{
    Task<string?> OpenFormFileAsync(string? initialDirectory = null);
    Task<string?> SaveFormFileAsync(string? suggestedFileName = null, string? initialDirectory = null);
}
