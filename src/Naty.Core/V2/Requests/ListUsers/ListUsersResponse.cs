using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.ListUsers
{
    public sealed class ListUsersResponse
    {
        [JsonPropertyName("id")]
        public Guid? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("lastSeen")]
        public string LastSeen { get; set; }

        [JsonPropertyName("queues")]
        public IEnumerable<UsersQueues> Queues { get; set; }
    }
}
