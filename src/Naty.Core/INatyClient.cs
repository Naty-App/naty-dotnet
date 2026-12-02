using Naty.Core.Interfaces;
using Naty.Core.Services.Interfaces;

namespace Naty.Core
{
    public interface INatyClient
    {
        /// <summary>
        /// Provides access to campaign-related operations, such as creating, starting, suspending, and retrieving campaign details.
        /// </summary>
        /// <remarks>
        /// This service allows managing campaigns, including scheduling, monitoring status, and handling bulk messages.
        /// </remarks>
        ICampaignService CampaignService { get; }

        /// <summary>
        /// Provides access to channel-related operations, such as retrieving available channels and their connection statuses.
        /// </summary>
        /// <remarks>
        /// This service is used to interact with communication channels (e.g., WhatsApp, SMS) and their configurations.
        /// </remarks>
        IChannelService ChannelService { get; }

        /// <summary>
        /// Provides access to message-related operations, such as sending individual or bulk messages instantly or scheduled.
        /// </summary>
        /// <remarks>
        /// This service allows sending messages to recipients, either immediately or at a scheduled time, and supports media attachments.
        /// </remarks>
        IMessageService MessageService { get; }

        /// <summary>
        /// Provides access to queue-related operations, such as listing all available queues and their details.
        /// </summary>
        /// <remarks>
        /// This service is used to manage and monitor message queues, which organize and prioritize message delivery.
        /// </remarks>
        IQueueService QueueService { get; }

        /// <summary>
        /// Provides access to user-related operations, such as listing all users associated with the company.
        /// </summary>
        /// <remarks>
        /// This service allows retrieving user information, such as names, emails, and roles, for management and auditing purposes.
        /// </remarks>
        IUserService UserService { get; }

        /// <summary>
        /// Provides access to WhatsApp-related operations, such as listing available WhatsApp connections and their statuses.
        /// </summary>
        /// <remarks>
        /// This service is used to manage WhatsApp connections, including restarting disconnected connections and monitoring their status.
        /// </remarks>
        IWhatsappService WhatsappService { get; }

        /// <summary>
        /// Provides access to the company AI (Langchain) configuration (API v2 <c>/config</c>).
        /// </summary>
        ILangchainConfigService LangchainConfigService { get; }

        /// <summary>
        /// Provides access to all API v3 operations.
        /// </summary>
        INatyClientV3 V3 { get; }

        /// <summary>
        /// Provides access to the Inside external integration webhook protocol.
        /// </summary>
        IInsideIntegrationService Inside { get; }
    }
}
