using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface ICampaignServiceV3
    {
        Task<PaginatedResult<CampaignInfoV3>> ListAsync(CampaignFilterV3 filter);
        Task<CampaignInfoV3> GetAsync(Guid campaignId);
        Task<CampaignInfoV3> CreateAsync(CampaignRequestV3 request);
        Task<CampaignInfoV3> CreateInstantAsync(CampaignRequestV3 request);
        Task SuspendAsync(Guid campaignId);
        Task ResumeAsync(Guid campaignId);
        Task DeleteAsync(Guid campaignId);
    }
}
