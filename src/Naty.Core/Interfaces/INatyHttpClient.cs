using System.Threading;
using Naty.Core.V2.Requests.Commons;
using Naty.Core.V2.Requests.CreateCampaign;
using Naty.Core.V2.Requests.CreateCampaignInstantly;
using Naty.Core.V2.Requests.DeleteCampaign;
using Naty.Core.V2.Requests.GetCampaignSummary;
using Naty.Core.V2.Requests.ListChannel;
using Naty.Core.V2.Requests.ListQueues;
using Naty.Core.V2.Requests.ListUsers;
using Naty.Core.V2.Requests.ListWhatsapp;
using Naty.Core.V2.Requests.SendMessage;
using Naty.Core.V2.Requests.SendMessageInstatly;
using Naty.Core.V2.Requests.StartCampaign;
using Naty.Core.V2.Requests.StartWhatsapp;
using Naty.Core.V2.Requests.SuspendCampaign;
using Naty.Core.V2.Requests.UploadMedia;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Interfaces
{
    public interface INatyHttpClient : IDisposable
    {
        Task<Response<CreateCampaignResponse>> CreateCampaignAsync(CreateCampaignRequest campaign, CancellationToken cancellationToken = default);
        Task<Response<CreateCampaignInstantlyResponse>> CreateCampaignInstantlyAsync(CreateCampaignRequest campaign, CancellationToken cancellationToken = default);
        Task<Response<DeleteCampaignResponse>> DeleteCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default);
        Task<Response<GetCampaignSummaryResponse[]>> GetCampaignSummaryAsync(Guid campaignId, CancellationToken cancellationToken = default);
        Task<Response<ListChannelResponse[]>> ListChannelAsync(CancellationToken cancellationToken = default);
        Task<Response<ListQueuesRequest[]>> ListQueuesAsync(CancellationToken cancellationToken = default);
        Task<Response<ListUsersResponse[]>> ListUsersAsync(CancellationToken cancellationToken = default);
        Task<Response<ListWhatsappResponse[]>> ListWhatsappsAsync(CancellationToken cancellationToken = default);
        Task<Response<SendMessageResponse[]>> SendMessageAsync(SendMessageRequest message, CancellationToken cancellationToken = default);
        Task<Response<SendMessageInstatlyResponse[]>> SendMessageInstatlyAsync(SendMessageInstatlyRequest message, CancellationToken cancellationToken = default);
        Task<Response<StartCampaignResponse>> StartCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default);
        Task<Response<StartWhatsappResponse>> StartWhatsappConnectionAsync(Guid whatsappId, CancellationToken cancellationToken = default);
        Task<Response<SuspendCampaignResponse>> SuspendCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default);
        Task<Response<UploadMediasResponse>> UploadMedias(IEnumerable<UploadMediasRequest> medias, CancellationToken cancellationToken = default);

        // /api/v2/config returns the payload directly (no Response<T> wrapper).
        Task<Naty.Core.Models.LangchainConfigResponse> GetLangchainConfigAsync(CancellationToken cancellationToken = default);
        Task<Naty.Core.Models.LangchainConfigResponse> UpdateLangchainConfigAsync(Naty.Core.Models.UpdateLangchainConfigRequest request, CancellationToken cancellationToken = default);
    }
}