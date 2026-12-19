using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls.ApplicationLifetimes;

namespace Formix.Services;

public interface IApplicationService
{
    bool IsClassicDesktopStyleApplicationLifetime(
        [NotNullWhen(true)] out IClassicDesktopStyleApplicationLifetime? desktop);
}
