using System.Threading;
using System.Threading.Tasks;
using Formix.Models;

namespace Formix.Services;

public interface IPostgresService
{
    Task<Result> TestConnectionAsync(ConnectionProps props, CancellationToken cancellationToken = default);
}
