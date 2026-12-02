using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IQueueServiceV3
    {
        Task<PaginatedResult<QueueInfoV3>> ListAsync(QueueFilter filter, CancellationToken cancellationToken = default);
        Task<QueueInfoV3> GetAsync(Guid queueId, CancellationToken cancellationToken = default);
    }
}
