using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IConnectionService
    {
        Task<PaginatedResult<ConnectionInfo>> ListAsync(ConnectionFilter filter);
        Task<ConnectionInfo> GetAsync(Guid connectionId);
        Task RestartAsync(Guid connectionId);
    }
}
