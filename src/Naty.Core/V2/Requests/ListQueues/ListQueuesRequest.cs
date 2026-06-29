using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.ListQueues
{
    public sealed class ListQueuesRequest
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("users")]
        public IEnumerable<QueueUser> Users { get; set; }
    }
}
