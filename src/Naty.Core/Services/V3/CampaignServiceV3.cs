using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class CampaignServiceV3 : V3ServiceBase, ICampaignServiceV3
    {
        public CampaignServiceV3(IV3HttpClient client) : base(client) { }
        public CampaignServiceV3(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<CampaignInfoV3>> ListAsync(CampaignFilterV3 filter)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<CampaignInfoV3>("api/v3/campaigns", query);
        }

        public Task<CampaignInfoV3> GetAsync(Guid campaignId)
        {
            return _client.GetAsync<CampaignInfoV3>($"api/v3/campaigns/{campaignId}", null);
        }

        public Task<CampaignInfoV3> CreateAsync(CampaignRequestV3 request)
        {
            return _client.PostAsync<CampaignRequestV3, CampaignInfoV3>("api/v3/campaigns", request);
        }

        public Task<CampaignInfoV3> CreateInstantAsync(CampaignRequestV3 request)
        {
            return _client.PostAsync<CampaignRequestV3, CampaignInfoV3>("api/v3/campaigns/instant", request);
        }

        public Task SuspendAsync(Guid campaignId)
        {
            return _client.PatchAsync<object>($"api/v3/campaigns/{campaignId}/suspend", null);
        }

        public Task ResumeAsync(Guid campaignId)
        {
            return _client.PatchAsync<object>($"api/v3/campaigns/{campaignId}/resume", null);
        }

        public Task DeleteAsync(Guid campaignId)
        {
            return _client.DeleteAsync($"api/v3/campaigns/{campaignId}");
        }
    }
}
