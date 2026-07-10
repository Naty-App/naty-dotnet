using System;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.ListWhatsapp
{
    public sealed class ListWhatsappResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("channelId")]
        public Guid? ChannelId { get; set; }

        [JsonPropertyName("companyCode")]
        public string? CompanyCode { get; set; }

    }
}
