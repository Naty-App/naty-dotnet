using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.StartWhatsapp
{
    public sealed class StartWhatsappResponse
    {
        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
