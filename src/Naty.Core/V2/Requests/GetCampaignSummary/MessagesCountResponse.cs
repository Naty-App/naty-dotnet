using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.GetCampaignSummary
{
    public sealed class MessagesCountResponse
    {
        [JsonPropertyName("scheduled")]
        public int Scheduled { get; set; }

        [JsonPropertyName("pending")]
        public int Pending { get; set; }

        [JsonPropertyName("sent")]
        public int Sent { get; set; }

        [JsonPropertyName("received")]
        public int Received { get; set; }

        [JsonPropertyName("read")]
        public int Read { get; set; }

        [JsonPropertyName("invalidNumber")]
        public int InvalidNumber { get; set; }
    }
}
