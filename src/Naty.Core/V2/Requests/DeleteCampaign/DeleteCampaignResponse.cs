using System;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.DeleteCampaign
{
    public sealed class DeleteCampaignResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("campaignId")]
        public Guid CampaignId { get; set; }
    }
}
