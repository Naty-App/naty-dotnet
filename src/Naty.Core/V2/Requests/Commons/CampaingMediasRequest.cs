using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.Commons
{
    public sealed class CampaingMediasRequest
    {
        [JsonPropertyName("order")]
        public int Order { get; set; }

        [JsonPropertyName("mediaKey")]
        public string MediaKey { get; set; }

        [JsonPropertyName("mediaType")]
        public string MediaType { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

}
