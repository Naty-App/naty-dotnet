using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.Commons
{
    public sealed class Response<T> where T : class
    {
        [JsonPropertyName("Successed")]
        public bool Succeed { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public T Data { get; set; }

        [JsonPropertyName("error")]
        public string Error { get; set; }

        public RateLimiterInfo Limiter { get; set; }
    }
}
