using System;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.GetCampaignSummary
{
    public sealed class GetCampaignSummaryResponse
    {
        [JsonPropertyName("campaignId")]
        public Guid CampaignId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("messagesCount")]
        public MessagesCountResponse MessagesCount { get; set; }
    }
}
