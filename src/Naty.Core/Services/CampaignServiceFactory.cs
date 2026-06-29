using Microsoft.Extensions.Logging;
using Naty.Core.Enums;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services
{
    internal sealed class CampaignServiceFactory : ICampaignService
    {
        private readonly ICampaignService _campaignService;

        public CampaignServiceFactory(
            ApiVersion apiVersion,
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase>? logger = null)
        {
            switch (apiVersion)
            {
                case ApiVersion.V1:
                    throw new Exception("This API version has been deprecated");
                case ApiVersion.V2:
                    _campaignService = new V2.CampaignService(client, settings, logger);
                    break;
                default:
                    _campaignService = new V2.CampaignService(client, settings, logger);
                    break;
            }
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request)
        {
            return await _campaignService.CreateAsync(request);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request, CampaignRequestOptions options)
        {
            return await _campaignService.CreateAsync(request, options);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaingId)
        {
            return await _campaignService.GetSummaryAsync(campaingId);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaingId, IRequestOptions options)
        {
            return await _campaignService.GetSummaryAsync(campaingId, options);
        }

        /// <inheritdoc/>
        public async Task<StartCampaignResponse> StartAsync(Guid campaignId)
        {
            return await _campaignService.StartAsync(campaignId);
        }

        /// <inheritdoc/>
        public async Task<StartCampaignResponse> StartAsync(Guid campaingId, IRequestOptions options)
        {
            return await _campaignService.StartAsync(campaingId, options);
        }

        /// <inheritdoc/>
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId)
        {
            return await _campaignService.SuspendAsync(campaignId);
        }

        /// <inheritdoc/>
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaingId, IRequestOptions options)
        {
            return await _campaignService.SuspendAsync(campaingId, options);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request)
        {
            return await _campaignService.CreateInstantlyAsync(request);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CampaignRequestOptions options)
        {
            return await _campaignService.CreateInstantlyAsync(request, options);
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId)
        {
            return await _campaignService.DeleteAsync(campaignId);
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, IRequestOptions options)
        {
            return await _campaignService.DeleteAsync(campaignId, options);
        }
    }
}
