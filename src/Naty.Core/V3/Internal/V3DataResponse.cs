using System.Text.Json.Serialization;

namespace Naty.Core.V3.Internal
{
    internal class V3DataResponse<T>
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; }

        [JsonPropertyName("data")]
        public T Data { get; set; }
    }
}
