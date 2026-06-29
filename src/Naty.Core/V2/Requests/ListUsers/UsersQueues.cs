using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.ListUsers
{
    public sealed class UsersQueues
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
