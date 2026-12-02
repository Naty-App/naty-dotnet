using Microsoft.Extensions.Logging;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.V3.Internal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Naty.Core.V3
{
    public sealed class V3HttpClient : IV3HttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<V3HttpClient> _logger;

        private static readonly JsonSerializerOptions SerializeOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            // The V3 API is camelCase and validates bodies strictly; explicit [JsonPropertyName] still wins.
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        private static readonly JsonSerializerOptions DeserializeOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        public V3HttpClient(Uri baseUrl, string jwtToken) : this(baseUrl, jwtToken, null)
        {
        }

        public V3HttpClient(Uri baseUrl, string jwtToken, ILogger<V3HttpClient> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient { BaseAddress = baseUrl };
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);
        }

        /// <summary>Uses a caller-supplied <see cref="HttpClient"/> (e.g. from IHttpClientFactory). BaseAddress and Authorization must already be configured.</summary>
        public V3HttpClient(HttpClient httpClient, ILogger<V3HttpClient> logger = null)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger;
        }

        public async Task<T> GetAsync<T>(string path, Dictionary<string, string> queryParams) where T : class
        {
            var uri = BuildUri(path, queryParams);
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            var response = await SendAsync(request);
            var envelope = await DeserializeAsync<V3DataResponse<T>>(response);
            return envelope.Data;
        }

        public async Task<TEnvelope> GetEnvelopeAsync<TEnvelope>(string path, Dictionary<string, string> queryParams) where TEnvelope : class
        {
            var uri = BuildUri(path, queryParams);
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            var response = await SendAsync(request);
            return await DeserializeAsync<TEnvelope>(response);
        }

        public async Task<PaginatedResult<T>> GetPagedAsync<T>(string path, Dictionary<string, string> queryParams) where T : class
        {
            var uri = BuildUri(path, queryParams);
            var request = new HttpRequestMessage(HttpMethod.Get, uri);
            var response = await SendAsync(request);
            var envelope = await DeserializeAsync<V3PagedDataResponse<T>>(response);
            return new PaginatedResult<T>
            {
                Data = envelope.Data,
                Pagination = envelope.Pagination == null ? null : new PaginationInfo
                {
                    Total = envelope.Pagination.Total,
                    Limit = envelope.Pagination.Limit,
                    Page = envelope.Pagination.Page,
                }
            };
        }

        public async Task<T> PostAsync<TBody, T>(string path, TBody body) where T : class
        {
            return await PostAsync<TBody, T>(path, body, null);
        }

        public async Task<T> PostAsync<TBody, T>(string path, TBody body, Dictionary<string, string> headers) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = SerializeBody(body)
            };
            ApplyHeaders(request, headers);
            var response = await SendAsync(request);
            var envelope = await DeserializeAsync<V3DataResponse<T>>(response);
            return envelope.Data;
        }

        public async Task PostAsync<TBody>(string path, TBody body)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = SerializeBody(body)
            };
            await SendAsync(request);
        }

        public async Task<T> PutAsync<TBody, T>(string path, TBody body) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Put, path)
            {
                Content = SerializeBody(body)
            };
            var response = await SendAsync(request);
            var envelope = await DeserializeAsync<V3DataResponse<T>>(response);
            return envelope.Data;
        }

        public async Task<T> PatchAsync<TBody, T>(string path, TBody body) where T : class
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), path)
            {
                Content = SerializeBody(body)
            };
            var response = await SendAsync(request);
            var envelope = await DeserializeAsync<V3DataResponse<T>>(response);
            return envelope.Data;
        }

        public async Task PatchAsync<TBody>(string path, TBody body)
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), path)
            {
                Content = SerializeBody(body)
            };
            await SendAsync(request);
        }

        public async Task DeleteAsync(string path)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, path);
            await SendAsync(request);
        }

        public async Task<T> DeleteAsync<T>(string path) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, path);
            var response = await SendAsync(request);
            var envelope = await DeserializeAsync<V3DataResponse<T>>(response);
            return envelope.Data;
        }

        public Task<T> UploadAsync<T>(string path, IEnumerable<MediaUploadItem> items) where T : class
        {
            return UploadAsync<T>(path, "media", items);
        }

        public async Task<T> UploadAsync<T>(string path, string fieldName, IEnumerable<MediaUploadItem> items) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Post, path);
            var multipart = new MultipartFormDataContent();
            foreach (var item in items)
            {
                var fileContent = new StreamContent(item.Content);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(item.ContentType);
                multipart.Add(fileContent, fieldName, item.FileName);
            }
            request.Content = multipart;
            var response = await SendAsync(request);
            var envelope = await DeserializeAsync<V3DataResponse<T>>(response);
            return envelope.Data;
        }

        public async Task<T> GetRawAsync<T>(string path, Dictionary<string, string> queryParams) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Get, BuildUri(path, queryParams));
            var response = await SendAsync(request);
            return await DeserializeAsync<T>(response);
        }

        public async Task<T> PostRawAsync<TBody, T>(string path, TBody body) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = SerializeBody(body) };
            var response = await SendAsync(request);
            return await DeserializeAsync<T>(response);
        }

        public async Task<T> PutRawAsync<TBody, T>(string path, TBody body) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Put, path) { Content = SerializeBody(body) };
            var response = await SendAsync(request);
            return await DeserializeAsync<T>(response);
        }

        public async Task<T> PatchRawAsync<TBody, T>(string path, TBody body) where T : class
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), path) { Content = SerializeBody(body) };
            var response = await SendAsync(request);
            return await DeserializeAsync<T>(response);
        }

        public void Dispose() => _httpClient?.Dispose();

        private static string BuildUri(string path, Dictionary<string, string> queryParams)
        {
            if (queryParams == null || queryParams.Count == 0)
                return path;

            var sb = new StringBuilder(path);
            sb.Append('?');
            foreach (var kvp in queryParams)
            {
                sb.Append(Uri.EscapeDataString(kvp.Key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(kvp.Value));
                sb.Append('&');
            }
            return sb.ToString().TrimEnd('&');
        }

        private static StringContent SerializeBody<T>(T body)
        {
            return new StringContent(
                JsonSerializer.Serialize(body, SerializeOptions),
                Encoding.UTF8,
                "application/json");
        }

        private static void ApplyHeaders(HttpRequestMessage request, Dictionary<string, string> headers)
        {
            if (headers == null)
                return;

            foreach (var header in headers)
            {
                if (!string.IsNullOrEmpty(header.Key) && header.Value != null)
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                _logger?.LogDebug("[{Method}] {Uri}: sending", request.Method, request.RequestUri);
                var response = await _httpClient.SendAsync(request);
                sw.Stop();
                _logger?.LogDebug("[{Method}] {Uri}: {StatusCode} ({ElapsedMs}ms)",
                    request.Method, request.RequestUri, (int)response.StatusCode, sw.ElapsedMilliseconds);

                await EnsureSuccessAsync(response);
                return response;
            }
            catch (HttpRequestException httpEx)
            {
                throw new NatyHttpRequestException(request, httpEx);
            }
        }

        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            var statusCode = (int)response.StatusCode;
            if (statusCode >= 200 && statusCode < 300)
                return;

            V3ErrorResponse errorResponse = null;
            try
            {
                var raw = await response.Content.ReadAsStringAsync();
                errorResponse = JsonSerializer.Deserialize<V3ErrorResponse>(raw, DeserializeOptions);
            }
            catch
            {
                // ignore deserialization failures
            }

            var requestId = errorResponse?.RequestId;
            var message = errorResponse?.Message ?? response.ReasonPhrase ?? $"HTTP {statusCode}";

            if (statusCode == 429)
                throw new MaxRequestPerHourException(message, 0, 0, DateTime.UtcNow);

            throw new NatyApiV3Exception(statusCode, requestId, message);
        }

        private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, DeserializeOptions);
        }
    }
}
