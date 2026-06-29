using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.UploadMedia
{
    public sealed class UploadMediasResponse
    {
        [JsonPropertyName("mediaKeys")]
        public IEnumerable<string> MediaKeys { get; set; }
    }
}
