namespace Naty.Core.Models.V3
{
    public static class ConnectionStatus
    {
        public const string Connected = "CONNECTED";
        public const string Disconnected = "DISCONNECTED";
        public const string Opening = "OPENING";
    }

    public static class TicketStatusV3
    {
        public const string Open = "OPEN";
        public const string Pending = "PENDING";
        public const string Closed = "CLOSED";
    }

    public static class TagOrigin
    {
        public const string Contact = "contact";
        public const string Ticket = "ticket";
        public const string Board = "board";
    }

    public static class CampaignStatus
    {
        public const string Scheduled = "SCHEDULED";
        public const string Starting = "STARTING";
        public const string Active = "ACTIVE";
        public const string Suspended = "SUSPENDED";
        public const string Concluded = "CONCLUDED";
        public const string Deleting = "DELETING";
    }

    public static class MediaTypeV3
    {
        public const string Image = "image";
        public const string Document = "document";
        public const string Video = "video";
        public const string Audio = "audio";
        public const string Sticker = "sticker";
    }

    public static class WebhookTrigger
    {
        public const string TicketCreated = "ticket.created";
        public const string TicketUpdated = "ticket.updated";
        public const string TicketClosed = "ticket.closed";
        public const string MessageReceived = "message.received";
        public const string MessageSent = "message.sent";
        public const string MessageAck = "message.ack";
        public const string ContactCreated = "contact.created";
        public const string ContactUpdated = "contact.updated";
        public const string CampaignCreated = "campaign.created";
        public const string CampaignStatusChanged = "campaign.status_changed";
        public const string ConnectionStatusChanged = "connection.status_changed";
    }

    public static class UserProfile
    {
        public const string Admin = "admin";
        public const string Supervisor = "supervisor";
        public const string User = "user";
    }
}
