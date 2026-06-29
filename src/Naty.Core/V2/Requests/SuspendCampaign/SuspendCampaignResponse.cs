using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.SuspendCampaign
{
    public sealed class SuspendCampaignResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("campaignId")]
        public string CampaignId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
