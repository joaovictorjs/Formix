using System.Threading.Tasks;

namespace Formix.Services;

public interface IMessageBoxService
{
    Task ShowSuccessAsync(string title, string message);
    Task ShowErrorAsync(string title, string message);
    Task ShowInfoAsync(string title, string message);
}
