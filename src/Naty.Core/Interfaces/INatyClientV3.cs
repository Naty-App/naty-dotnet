using Naty.Core.Services.V3.Interfaces;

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
    }
}
