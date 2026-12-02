using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Services.V3;
using Naty.Core.Services.V3.Interfaces;

namespace Naty.Core.V3
{
    public sealed class NatyClientV3 : INatyClientV3
    {
        private readonly IV3HttpClient _client;

        public IConnectionService Connections { get; }
        public IChannelServiceV3 Channels { get; }
        public IQueueServiceV3 Queues { get; }
        public IUserServiceV3 Users { get; }
        public IUsageService Usage { get; }
        public ITagService Tags { get; }
        public IContactService Contacts { get; }
        public IContactCustomFieldService ContactCustomFields { get; }
        public ITicketService Tickets { get; }
        public IMessageServiceV3 Messages { get; }
        public IMediaService Medias { get; }
        public ICampaignServiceV3 Campaigns { get; }
        public IWebhookService Webhooks { get; }
        public IChatFlowService ChatFlow { get; }
        public IMetaTemplateService MetaTemplates { get; }

        public NatyClientV3(IV3HttpClient client) : this(client, null)
        {
        }

        public NatyClientV3(IV3HttpClient client, ILogger<V3ServiceBase> serviceLogger)
        {
            _client = client;
            Connections = new ConnectionService(client, serviceLogger);
            Channels = new ChannelServiceV3(client, serviceLogger);
            Queues = new QueueServiceV3(client, serviceLogger);
            Users = new UserServiceV3(client, serviceLogger);
            Usage = new UsageService(client, serviceLogger);
            Tags = new TagService(client, serviceLogger);
            Contacts = new ContactService(client, serviceLogger);
            ContactCustomFields = new ContactCustomFieldService(client, serviceLogger);
            Tickets = new TicketService(client, serviceLogger);
            Messages = new MessageServiceV3(client, serviceLogger);
            Medias = new MediaService(client, serviceLogger);
            Campaigns = new CampaignServiceV3(client, serviceLogger);
            Webhooks = new WebhookService(client, serviceLogger);
            ChatFlow = new ChatFlowService(client, serviceLogger);
            MetaTemplates = new MetaTemplateService(client, serviceLogger);
        }

        public System.Threading.Tasks.Task<Naty.Core.Models.V3.HealthInfo> GetHealthAsync(CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<Naty.Core.Models.V3.HealthInfo>("api/v3", null, cancellationToken);
        }
    }
}
