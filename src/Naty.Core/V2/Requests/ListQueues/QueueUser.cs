using System;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.ListQueues
{
    public sealed class QueueUser
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }
    }
}
