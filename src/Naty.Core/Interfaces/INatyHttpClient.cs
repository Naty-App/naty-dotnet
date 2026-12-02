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
        Task<Response<CreateCampaignResponse>> CreateCampaignAsync(CreateCampaignRequest campaign);
        Task<Response<CreateCampaignInstantlyResponse>> CreateCampaignInstantlyAsync(CreateCampaignRequest campaign);
        Task<Response<DeleteCampaignResponse>> DeleteCampaignAsync(Guid campaignId);
        Task<Response<GetCampaignSummaryResponse[]>> GetCampaignSummaryAsync(Guid campaignId);
        Task<Response<ListChannelResponse[]>> ListChannelAsync();
        Task<Response<ListQueuesRequest[]>> ListQueuesAsync();
        Task<Response<ListUsersResponse[]>> ListUsersAsync();
        Task<Response<ListWhatsappResponse[]>> ListWhatsappsAsync();
        Task<Response<SendMessageResponse[]>> SendMessageAsync(SendMessageRequest message);
        Task<Response<SendMessageInstatlyResponse[]>> SendMessageInstatlyAsync(SendMessageInstatlyRequest message);
        Task<Response<StartCampaignResponse>> StartCampaignAsync(Guid campaignId);
        Task<Response<StartWhatsappResponse>> StartWhatsappConnectionAsync(Guid whatsappId);
        Task<Response<SuspendCampaignResponse>> SuspendCampaignAsync(Guid campaignId);
        Task<Response<UploadMediasResponse>> UploadMedias(IEnumerable<UploadMediasRequest> medias);

        // /api/v2/config returns the payload directly (no Response<T> wrapper).
        Task<Naty.Core.Models.LangchainConfigResponse> GetLangchainConfigAsync();
        Task<Naty.Core.Models.LangchainConfigResponse> UpdateLangchainConfigAsync(Naty.Core.Models.UpdateLangchainConfigRequest request);
    }
}