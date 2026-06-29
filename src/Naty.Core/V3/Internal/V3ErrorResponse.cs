using System.Text.Json.Serialization;

namespace Naty.Core.V3.Internal
{
    internal class V3ErrorResponse
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("details")]
        public string[] Details { get; set; }
    }
}
