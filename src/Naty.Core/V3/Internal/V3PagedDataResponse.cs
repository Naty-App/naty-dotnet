using System.Text.Json.Serialization;

namespace Naty.Core.V3.Internal
{
    internal class V3PagedDataResponse<T>
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; }

        [JsonPropertyName("data")]
        public T[] Data { get; set; }

        [JsonPropertyName("pagination")]
        public V3PaginationWire Pagination { get; set; }
    }

    internal class V3PaginationWire
    {
        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("limit")]
        public int Limit { get; set; }

        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; set; }

        [JsonPropertyName("hasNextPage")]
        public bool HasNextPage { get; set; }

        [JsonPropertyName("hasPrevPage")]
        public bool HasPrevPage { get; set; }
    }
}
