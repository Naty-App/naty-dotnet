using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.ListChannel
{
    public sealed class ListChannelResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("whatsapps")]
        public IEnumerable<ChannelWhatsapp> Whatsapps { get; set; }
    }
}
