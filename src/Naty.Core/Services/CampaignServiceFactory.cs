using System.Threading;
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
            ILogger<ServiceBase> logger = null)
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
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request, CancellationToken cancellationToken = default)
        {
            return await _campaignService.CreateAsync(request, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request, CampaignRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _campaignService.CreateAsync(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await _campaignService.GetSummaryAsync(campaignId, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _campaignService.GetSummaryAsync(campaignId, options, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<StartCampaignResponse> StartAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await _campaignService.StartAsync(campaignId, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<StartCampaignResponse> StartAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _campaignService.StartAsync(campaignId, options, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await _campaignService.SuspendAsync(campaignId, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _campaignService.SuspendAsync(campaignId, options, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CancellationToken cancellationToken = default)
        {
            return await _campaignService.CreateInstantlyAsync(request, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CampaignRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _campaignService.CreateInstantlyAsync(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await _campaignService.DeleteAsync(campaignId, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _campaignService.DeleteAsync(campaignId, options, cancellationToken);
        }
    }
}
