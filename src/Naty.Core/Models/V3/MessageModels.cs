using System;

namespace Naty.Core.Models.V3
{
    public class MessageInfoV3
    {
        public Guid Id { get; set; }
        public string Body { get; set; }
        public string MediaKey { get; set; }
        public string MediaType { get; set; }
        public bool IsNote { get; set; }
        public string Ack { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SendMessageRequestV3
    {
        public Guid TicketId { get; set; }
        public string Body { get; set; }
        public string MediaKey { get; set; }
        public string MediaType { get; set; }
        public bool? IsNote { get; set; }
    }
}
