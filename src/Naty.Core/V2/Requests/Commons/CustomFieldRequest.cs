using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.Commons
{
    public sealed class CustomFieldRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }
    }
}
