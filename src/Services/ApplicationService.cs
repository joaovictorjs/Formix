using System.Diagnostics.CodeAnalysis;
using Avalonia;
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
}
