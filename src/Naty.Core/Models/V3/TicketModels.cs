using System;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class TicketInfo
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public Guid ContactId { get; set; }
        public Guid? QueueId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? WhatsappId { get; set; }
        public Guid? ChannelId { get; set; }
        public IEnumerable<ContactTagRef> Tags { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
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
