using System.Text.Json.Serialization;

namespace Naty.Core.V3.Internal
{
    /// <summary>API v3 error envelope: <c>{ success:false, requestId, error:{ code, message, details:[{field,message}] } }</c>.</summary>
    internal class V3ErrorResponse
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; }

        [JsonPropertyName("error")]
        public V3ErrorBody Error { get; set; }
    }

    internal class V3ErrorBody
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("details")]
        public V3ErrorDetailWire[] Details { get; set; }
    }

    internal class V3ErrorDetailWire
    {
        [JsonPropertyName("field")]
        public string Field { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
