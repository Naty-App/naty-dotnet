using System;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.ListChannel
{
    public sealed class ChannelWhatsapp
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
