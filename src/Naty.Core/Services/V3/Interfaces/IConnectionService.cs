using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IConnectionService
    {
        Task<PaginatedResult<ConnectionInfo>> ListAsync(ConnectionFilter filter, CancellationToken cancellationToken = default);
        Task<ConnectionInfo> GetAsync(Guid connectionId, CancellationToken cancellationToken = default);
        Task RestartAsync(Guid connectionId, CancellationToken cancellationToken = default);
    }
}
