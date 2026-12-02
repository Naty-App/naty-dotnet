using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface ICampaignServiceV3
    {
        Task<PaginatedResult<CampaignInfoV3>> ListAsync(CampaignFilterV3 filter, CancellationToken cancellationToken = default);
        Task<CampaignInfoV3> GetAsync(Guid campaignId, CancellationToken cancellationToken = default);
        Task<CampaignInfoV3> CreateAsync(CampaignRequestV3 request, CancellationToken cancellationToken = default);
        Task<CampaignInfoV3> CreateInstantAsync(CampaignRequestV3 request, CancellationToken cancellationToken = default);
        Task SuspendAsync(Guid campaignId, CancellationToken cancellationToken = default);
        Task ResumeAsync(Guid campaignId, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid campaignId, CancellationToken cancellationToken = default);
    }
}
