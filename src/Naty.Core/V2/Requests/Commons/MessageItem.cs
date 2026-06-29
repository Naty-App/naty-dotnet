using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.Commons
{
    public sealed class MessageItem
    {
        [JsonPropertyName("contactId")]
        public Guid? ContactId { get; set; }

        [JsonPropertyName("number")]
        public string Number { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("body")]
        public string Body { get; set; }

        [JsonPropertyName("mediaKey")]
        public string MediaKey { get; set; }

        [JsonPropertyName("mediaType")]
        public string MediaType { get; set; }

        [JsonPropertyName("integrationId")]
        public string IntegrationId { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("treatmentName")]
        public string TreatmentName { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }

        [JsonPropertyName("isNote")]
        public bool? IsNote { get; set; }

        [JsonPropertyName("templateName")]
        public string TemplateName { get; set; }

        [JsonPropertyName("customFields")]
        public IEnumerable<CustomFieldRequest> CustomFieldRequests { get; set; } = null;

        [JsonPropertyName("tags")]
        public IEnumerable<string> Tags { get; set; } = null;

        [JsonPropertyName("ticketTags")]
        public IEnumerable<string> TicketTags { get; set; } = null;
    }
}
