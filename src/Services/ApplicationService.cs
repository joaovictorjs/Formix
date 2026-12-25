using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace Formix.Services;

public sealed class ApplicationService : IApplicationService
{
    public bool IsClassicDesktopStyleApplicationLifetime(
        [NotNullWhen(true)] out IClassicDesktopStyleApplicationLifetime? desktop)
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime classicDesktop)
        {
            desktop = classicDesktop;
            return true;
        }

        desktop = null;
        return false;
    }

    public Window? GetActiveWindow()
    {
        if (!IsClassicDesktopStyleApplicationLifetime(out var desktop))
        {
            return null;
        }

        return desktop.Windows.LastOrDefault(window => window.IsActive && window.IsVisible)
            ?? desktop.Windows.LastOrDefault(window => window.IsVisible)
            ?? desktop.MainWindow;
    }

    public void Shutdown(int exitCode = 0)
    {
        if (IsClassicDesktopStyleApplicationLifetime(out var desktop))
        {
            desktop.Shutdown(exitCode);
        }
    }
}
