using System;
using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class TicketInfo
    {
        private Guid? _contactId, _queueId, _userId, _whatsappId, _channelId;

        public Guid Id { get; set; }
        public string ProtocolNumber { get; set; }
        public string Subject { get; set; }
        public string Status { get; set; }
        public int UnreadMessages { get; set; }
        public string LastMessage { get; set; }
        public string LastMessageType { get; set; }
        public DateTime? LastMessageTime { get; set; }
        public bool IsGroup { get; set; }

        public TicketContactRef Contact { get; set; }
        public TicketRef Queue { get; set; }
        public TicketRef User { get; set; }
        public TicketRef Channel { get; set; }
        public TicketWhatsappRef Whatsapp { get; set; }
        public IEnumerable<ContactTagRef> Tags { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // The API returns nested objects; these ids are derived from them (or can be set explicitly).
        [JsonIgnore] public Guid ContactId { get => _contactId ?? Contact?.Id ?? Guid.Empty; set => _contactId = value; }
        [JsonIgnore] public Guid? QueueId { get => _queueId ?? Queue?.Id; set => _queueId = value; }
        [JsonIgnore] public Guid? UserId { get => _userId ?? User?.Id; set => _userId = value; }
        [JsonIgnore] public Guid? WhatsappId { get => _whatsappId ?? Whatsapp?.Id; set => _whatsappId = value; }
        [JsonIgnore] public Guid? ChannelId { get => _channelId ?? Channel?.Id; set => _channelId = value; }
    }

    public class TicketRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class TicketContactRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Number { get; set; }
        public string ProfilePicUrl { get; set; }
    }

    public class TicketWhatsappRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }

    public class TicketRequest
    {
        public Guid ContactId { get; set; }
        public Guid? QueueId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? WhatsappId { get; set; }
        public Guid? ChannelId { get; set; }
        public string Status { get; set; }
        public IEnumerable<Guid> Tags { get; set; }
    }

    public class TicketPatchRequest
    {
        public string Status { get; set; }
        public Guid? QueueId { get; set; }
        public Guid? UserId { get; set; }
        public IEnumerable<Guid> Tags { get; set; }
    }
}
