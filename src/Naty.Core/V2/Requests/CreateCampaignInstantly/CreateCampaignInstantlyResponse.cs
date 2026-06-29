using System;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.CreateCampaignInstantly
{
    public sealed class CreateCampaignInstantlyResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("campaignId")]
        public Guid CampaignId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("scheduledMessages")]
        public int ScheduledMessages { get; set; }

        [JsonPropertyName("processedMessages")]
        public int ProcessedMessages { get; set; }

        [JsonPropertyName("sentFrom")]
        public string SentFrom { get; set; }

        [JsonPropertyName("minBatchDelay")]
        public int? MinBatchDelay { get; set; }

        [JsonPropertyName("maxBatchDelay")]
        public int? MaxBatchDelay { get; set; }

        [JsonPropertyName("minMsgInterval")]
        public int? MinMsgInterval { get; set; }

        [JsonPropertyName("maxMsgInterval")]
        public int? MaxMsgInterval { get; set; }
    }
}
