using System.Threading;
using Naty.Core.Services.V3.Interfaces;
using System.Threading.Tasks;

namespace Naty.Core.Interfaces
{
    public interface INatyClientV3
    {
        IConnectionService Connections { get; }
        IChannelServiceV3 Channels { get; }
        IQueueServiceV3 Queues { get; }
        IUserServiceV3 Users { get; }
        IUsageService Usage { get; }
        ITagService Tags { get; }
        IContactService Contacts { get; }
        IContactCustomFieldService ContactCustomFields { get; }
        ITicketService Tickets { get; }
        IMessageServiceV3 Messages { get; }
        IMediaService Medias { get; }
        ICampaignServiceV3 Campaigns { get; }
        IWebhookService Webhooks { get; }
        IChatFlowService ChatFlow { get; }
        IMetaTemplateService MetaTemplates { get; }

        /// <summary>Calls <c>GET /api/v3</c> to check that the API is reachable and the token is accepted.</summary>
        Task<Naty.Core.Models.V3.HealthInfo> GetHealthAsync(CancellationToken cancellationToken = default);
    }
}
