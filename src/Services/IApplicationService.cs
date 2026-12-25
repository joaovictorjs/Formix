using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace Formix.Services;

public interface IApplicationService
{
    bool IsClassicDesktopStyleApplicationLifetime(
        [NotNullWhen(true)] out IClassicDesktopStyleApplicationLifetime? desktop);

    Window? GetActiveWindow();

    void Shutdown(int exitCode = 0);
}
