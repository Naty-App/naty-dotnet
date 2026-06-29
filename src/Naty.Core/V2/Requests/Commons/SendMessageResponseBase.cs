using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.Commons
{
    public class SendMessageResponseBase
    {
        [JsonPropertyName("messageId")]
        public string MessageId { get; set; }

        [JsonPropertyName("integrationId")]
        public string IntegrationId { get; set; }
    }
}
