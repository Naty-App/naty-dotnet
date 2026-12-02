using System;
using System.Text.Json.Serialization;

namespace Naty.Core.Models.V3
{
    /// <summary>
    /// Message as returned by <c>POST /messages</c> (identified by <see cref="MessageId"/>) and by
    /// <c>GET /tickets/{id}/messages</c> (identified by <see cref="Id"/>, with <see cref="Timestamp"/>).
    /// </summary>
    public class MessageInfoV3
    {
        private Guid? _id, _messageId;

        /// <summary>Message id. List endpoints send <c>id</c>; POST /messages sends <c>messageId</c> - either fills both.</summary>
        public Guid Id { get => _id ?? _messageId ?? Guid.Empty; set => _id = value; }
        public Guid MessageId { get => _messageId ?? _id ?? Guid.Empty; set => _messageId = value; }
        public Guid? TicketId { get; set; }
        public string Body { get; set; }
        public bool FromMe { get; set; }
        public string Number { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; }
        public bool IsNote { get; set; }
        /// <summary>Numeric delivery status as sent by the API.</summary>
        public int? Ack { get; set; }
        public string AckLabel { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? Timestamp { get; set; }

        /// <summary>Never returned by the API; use <see cref="MediaUrl"/>.</summary>
        [JsonIgnore]
        [Obsolete("The API returns 'mediaUrl'. Use MediaUrl instead.")]
        public string MediaKey { get; set; }
    }

    /// <summary>Full message detail returned by <c>GET /api/v3/messages/{id}</c>.</summary>
    public class MessageDetailV3
    {
        public Guid Id { get; set; }
        public Guid MessageId { get; set; }
        public Guid TicketId { get; set; }
        public Guid? CampaignId { get; set; }
        public string Body { get; set; }
        public bool FromMe { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; }
        public string AckLabel { get; set; }
        public string ErrorReason { get; set; }
        public string Wid { get; set; }
        public string SentFrom { get; set; }
        public string DispatchStatus { get; set; }
        public string DispatchErrorReason { get; set; }
        public bool Retryable { get; set; }
        public DateTime? Timestamp { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public MessageSenderV3 Sender { get; set; }
        public MessageContactV3 Contact { get; set; }
    }

    public class MessageSenderV3
    {
        public string Type { get; set; }
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public bool IsContact { get; set; }
        public string Email { get; set; }
        public string Number { get; set; }
        public string WhatsappNumber { get; set; }
    }

    public class MessageContactV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string TreatmentName { get; set; }
        public string Number { get; set; }
        public string WhatsappNumber { get; set; }
        public string Email { get; set; }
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
