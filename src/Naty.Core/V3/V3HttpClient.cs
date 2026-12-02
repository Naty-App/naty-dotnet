using Microsoft.Extensions.Logging;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.V3.Internal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace Naty.Core.V3
{
    /// <summary>Tuning knobs for <see cref="V3HttpClient"/>.</summary>
    public sealed class V3HttpClientOptions
    {
        /// <summary>How many times a request rejected with HTTP 429 is retried. 0 disables retries. Default: 1.</summary>
        public int MaxRetries { get; set; } = 1;

        /// <summary>Longest wait honoured between retries. If the server asks for more, the 429 is raised immediately. Default: 60s.</summary>
        public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromSeconds(60);

        /// <summary>Wait used when a 429 carries no Retry-After information. Default: 5s.</summary>
        public TimeSpan DefaultRetryDelay { get; set; } = TimeSpan.FromSeconds(5);
    }

    public sealed class V3HttpClient : IV3HttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<V3HttpClient> _logger;
        private readonly V3HttpClientOptions _options;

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
            : this(baseUrl, jwtToken, logger, null)
        {
        }

        public V3HttpClient(Uri baseUrl, string jwtToken, ILogger<V3HttpClient> logger, V3HttpClientOptions options)
        {
            _logger = logger;
            _options = options ?? new V3HttpClientOptions();
            _httpClient = new HttpClient { BaseAddress = baseUrl };
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);
        }

        /// <summary>Uses a caller-supplied <see cref="HttpClient"/> (e.g. from IHttpClientFactory). BaseAddress and Authorization must already be configured. The client is not disposed by <see cref="Dispose"/>.</summary>
        public V3HttpClient(HttpClient httpClient, ILogger<V3HttpClient> logger = null, V3HttpClientOptions options = null)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger;
            _options = options ?? new V3HttpClientOptions();
            _ownsHttpClient = false;
        }

        private readonly bool _ownsHttpClient = true;

        public async Task<T> GetAsync<T>(string path, Dictionary<string, string> queryParams, CancellationToken cancellationToken = default) where T : class
        {
            var uri = BuildUri(path, queryParams);
            var envelope = await SendAndReadAsync<V3DataResponse<T>>(() => new HttpRequestMessage(HttpMethod.Get, uri), cancellationToken: cancellationToken);
            return envelope == null ? null : envelope.Data;
        }

        public Task<TEnvelope> GetEnvelopeAsync<TEnvelope>(string path, Dictionary<string, string> queryParams, CancellationToken cancellationToken = default) where TEnvelope : class
        {
            var uri = BuildUri(path, queryParams);
            return SendAndReadAsync<TEnvelope>(() => new HttpRequestMessage(HttpMethod.Get, uri), cancellationToken: cancellationToken);
        }

        public async Task<PaginatedResult<T>> GetPagedAsync<T>(string path, Dictionary<string, string> queryParams, CancellationToken cancellationToken = default) where T : class
        {
            var uri = BuildUri(path, queryParams);
            var envelope = await SendAndReadAsync<V3PagedDataResponse<T>>(() => new HttpRequestMessage(HttpMethod.Get, uri), cancellationToken: cancellationToken);
            if (envelope == null)
                return new PaginatedResult<T> { Data = Array.Empty<T>() };

            return new PaginatedResult<T>
            {
                Data = envelope.Data,
                Pagination = envelope.Pagination == null ? null : new PaginationInfo
                {
                    Total = envelope.Pagination.Total,
                    Limit = envelope.Pagination.Limit,
                    Page = envelope.Pagination.Page,
                    TotalPages = envelope.Pagination.TotalPages,
                    HasNextPage = envelope.Pagination.HasNextPage,
                    HasPrevPage = envelope.Pagination.HasPrevPage,
                }
            };
        }

        public Task<T> PostAsync<TBody, T>(string path, TBody body, CancellationToken cancellationToken = default) where T : class
        {
            return PostAsync<TBody, T>(path, body, null, cancellationToken);
        }

        public async Task<T> PostAsync<TBody, T>(string path, TBody body, Dictionary<string, string> headers, CancellationToken cancellationToken = default) where T : class
        {
            var envelope = await SendAndReadAsync<V3DataResponse<T>>(() =>
            {
                var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = SerializeBody(body) };
                ApplyHeaders(request, headers);
                return request;
            }, cancellationToken: cancellationToken);
            return envelope == null ? null : envelope.Data;
        }

        public Task PostAsync<TBody>(string path, TBody body, CancellationToken cancellationToken = default)
        {
            return SendAsync(() => new HttpRequestMessage(HttpMethod.Post, path) { Content = SerializeBody(body) }, cancellationToken: cancellationToken);
        }

        public async Task<T> PutAsync<TBody, T>(string path, TBody body, CancellationToken cancellationToken = default) where T : class
        {
            var envelope = await SendAndReadAsync<V3DataResponse<T>>(
                () => new HttpRequestMessage(HttpMethod.Put, path) { Content = SerializeBody(body) }, cancellationToken: cancellationToken);
            return envelope == null ? null : envelope.Data;
        }

        public async Task<T> PatchAsync<TBody, T>(string path, TBody body, CancellationToken cancellationToken = default) where T : class
        {
            var envelope = await SendAndReadAsync<V3DataResponse<T>>(
                () => new HttpRequestMessage(new HttpMethod("PATCH"), path) { Content = SerializeBody(body) }, cancellationToken: cancellationToken);
            return envelope == null ? null : envelope.Data;
        }

        public Task PatchAsync<TBody>(string path, TBody body, CancellationToken cancellationToken = default)
        {
            return SendAsync(() => new HttpRequestMessage(new HttpMethod("PATCH"), path) { Content = SerializeBody(body) }, cancellationToken: cancellationToken);
        }

        public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
        {
            return SendAsync(() => new HttpRequestMessage(HttpMethod.Delete, path), cancellationToken: cancellationToken);
        }

        public async Task<T> DeleteAsync<T>(string path, CancellationToken cancellationToken = default) where T : class
        {
            var envelope = await SendAndReadAsync<V3DataResponse<T>>(() => new HttpRequestMessage(HttpMethod.Delete, path), cancellationToken: cancellationToken);
            return envelope == null ? null : envelope.Data;
        }

        public Task<T> UploadAsync<T>(string path, IEnumerable<MediaUploadItem> items, CancellationToken cancellationToken = default) where T : class
        {
            return UploadAsync<T>(path, "media", items, cancellationToken);
        }

        public async Task<T> UploadAsync<T>(string path, string fieldName, IEnumerable<MediaUploadItem> items, CancellationToken cancellationToken = default) where T : class
        {
            // Upload streams are consumed by the first attempt, so uploads are never retried automatically.
            var envelope = await SendAndReadAsync<V3DataResponse<T>>(() =>
            {
                var multipart = new MultipartFormDataContent();
                foreach (var item in items)
                {
                    var fileContent = new StreamContent(item.Content);
                    fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(item.ContentType);
                    multipart.Add(fileContent, fieldName, item.FileName);
                }
                return new HttpRequestMessage(HttpMethod.Post, path) { Content = multipart };
            }, retryable: false, cancellationToken: cancellationToken);
            return envelope == null ? null : envelope.Data;
        }

        public Task<T> GetRawAsync<T>(string path, Dictionary<string, string> queryParams, CancellationToken cancellationToken = default) where T : class
        {
            var uri = BuildUri(path, queryParams);
            return SendAndReadAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, uri), cancellationToken: cancellationToken);
        }

        public Task<T> PostRawAsync<TBody, T>(string path, TBody body, CancellationToken cancellationToken = default) where T : class
        {
            return SendAndReadAsync<T>(() => new HttpRequestMessage(HttpMethod.Post, path) { Content = SerializeBody(body) }, cancellationToken: cancellationToken);
        }

        public Task<T> PutRawAsync<TBody, T>(string path, TBody body, CancellationToken cancellationToken = default) where T : class
        {
            return SendAndReadAsync<T>(() => new HttpRequestMessage(HttpMethod.Put, path) { Content = SerializeBody(body) }, cancellationToken: cancellationToken);
        }

        public Task<T> PatchRawAsync<TBody, T>(string path, TBody body, CancellationToken cancellationToken = default) where T : class
        {
            return SendAndReadAsync<T>(() => new HttpRequestMessage(new HttpMethod("PATCH"), path) { Content = SerializeBody(body) }, cancellationToken: cancellationToken);
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
                _httpClient?.Dispose();
        }

        private static string BuildUri(string path, Dictionary<string, string> queryParams)
        {
            if (queryParams == null || queryParams.Count == 0)
                return path;

            var sb = new StringBuilder(path);
            var separator = '?';
            foreach (var kvp in queryParams)
            {
                if (kvp.Value == null)
                    continue;

                sb.Append(separator);
                sb.Append(Uri.EscapeDataString(kvp.Key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(kvp.Value));
                separator = '&';
            }
            return sb.ToString();
        }

        /// <summary>Serializes the body as JSON; a null body is sent as no content rather than the literal "null".</summary>
        private static StringContent SerializeBody<T>(T body)
        {
            if (body == null)
                return null;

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

        private async Task<T> SendAndReadAsync<T>(Func<HttpRequestMessage> requestFactory, bool retryable = true, CancellationToken cancellationToken = default)
        {
            using (var response = await SendWithRetryAsync(requestFactory, retryable, cancellationToken))
            {
                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json))
                    return default;

                return JsonSerializer.Deserialize<T>(json, DeserializeOptions);
            }
        }

        private async Task SendAsync(Func<HttpRequestMessage> requestFactory, bool retryable = true, CancellationToken cancellationToken = default)
        {
            using (await SendWithRetryAsync(requestFactory, retryable, cancellationToken))
            {
            }
        }

        /// <summary>Sends the request, retrying HTTP 429 up to <see cref="V3HttpClientOptions.MaxRetries"/> times.</summary>
        private async Task<HttpResponseMessage> SendWithRetryAsync(Func<HttpRequestMessage> requestFactory, bool retryable, CancellationToken cancellationToken)
        {
            var attempt = 0;
            while (true)
            {
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    return await SendOnceAsync(requestFactory(), cancellationToken);
                }
                catch (MaxRequestPerHourException ex)
                    when (retryable && attempt < _options.MaxRetries && ex.RetryAfter <= _options.MaxRetryDelay)
                {
                    attempt++;
                    var delay = ex.RetryAfter > TimeSpan.Zero ? ex.RetryAfter : _options.DefaultRetryDelay;
                    _logger?.LogWarning("Rate limited (429). Retry {Attempt}/{Max} in {DelayMs}ms",
                        attempt, _options.MaxRetries, (int)delay.TotalMilliseconds);
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }

        private async Task<HttpResponseMessage> SendOnceAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var sw = Stopwatch.StartNew();
            HttpResponseMessage response = null;
            try
            {
                _logger?.LogDebug("[{Method}] {Uri}: sending", request.Method, request.RequestUri);
                response = await _httpClient.SendAsync(request, cancellationToken);
                sw.Stop();
                _logger?.LogDebug("[{Method}] {Uri}: {StatusCode} ({ElapsedMs}ms)",
                    request.Method, request.RequestUri, (int)response.StatusCode, sw.ElapsedMilliseconds);

                await EnsureSuccessAsync(response);
                return response;
            }
            catch (HttpRequestException httpEx)
            {
                response?.Dispose();
                throw new NatyHttpRequestException(request, httpEx);
            }
            catch
            {
                response?.Dispose();
                throw;
            }
            finally
            {
                request.Dispose();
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
            var message = errorResponse?.Error?.Message ?? response.ReasonPhrase ?? $"HTTP {statusCode}";

            if (statusCode == 429)
                throw BuildRateLimitException(response, message);

            var details = ParseDetails(errorResponse?.Error?.Details ?? default);

            throw new NatyApiV3Exception(statusCode, requestId, message, errorResponse?.Error?.Code, details);
        }

        /// <summary>Accepts both <c>[{field,message}]</c> and plain string entries.</summary>
        private static List<NatyApiErrorDetail> ParseDetails(JsonElement details)
        {
            var result = new List<NatyApiErrorDetail>();
            if (details.ValueKind != JsonValueKind.Array)
                return result;

            foreach (var item in details.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    result.Add(new NatyApiErrorDetail(null, item.GetString()));
                }
                else if (item.ValueKind == JsonValueKind.Object)
                {
                    string field = item.TryGetProperty("field", out var f) && f.ValueKind == JsonValueKind.String ? f.GetString() : null;
                    string msg = item.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String ? m.GetString() : item.GetRawText();
                    result.Add(new NatyApiErrorDetail(field, msg));
                }
            }

            return result;
        }

        /// <summary>Parses the JS Date string used by X-Rate-Limit-Reset, e.g. "Tue Jan 05 2027 10:00:00 GMT-0300 (Brasilia Standard Time)".</summary>
        internal static bool TryParseResetHeader(string raw, out DateTime utc)
        {
            utc = default;
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            var text = System.Text.RegularExpressions.Regex.Replace(raw.Trim(), @"\s*\(.*\)\s*$", "");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"GMT([+-])(\d{2})(\d{2})", "GMT$1$2:$3");
            if (DateTimeOffset.TryParseExact(text, "ddd MMM d yyyy HH:mm:ss 'GMT'zzz",
                    CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
                || DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out parsed))
            {
                utc = parsed.UtcDateTime;
                return true;
            }

            return false;
        }

        private static MaxRequestPerHourException BuildRateLimitException(HttpResponseMessage response, string message)
        {
            var limit = ReadIntHeader(response, "X-Rate-Limit-Limit");
            var remaining = ReadIntHeader(response, "X-Rate-Limit-Remaining");

            var retryAfter = TimeSpan.Zero;
            var retryAfterSeconds = ReadIntHeader(response, "X-Rate-Limit-Retry-After");
            if (retryAfterSeconds > 0)
            {
                retryAfter = TimeSpan.FromSeconds(retryAfterSeconds);
            }
            else if (response.Headers.RetryAfter != null)
            {
                retryAfter = response.Headers.RetryAfter.Delta
                    ?? (response.Headers.RetryAfter.Date.HasValue
                        ? response.Headers.RetryAfter.Date.Value - DateTimeOffset.UtcNow
                        : TimeSpan.Zero);
                if (retryAfter < TimeSpan.Zero) retryAfter = TimeSpan.Zero;
            }

            var reset = DateTime.UtcNow + retryAfter;
            if (response.Headers.TryGetValues("X-Rate-Limit-Reset", out var resetValues))
            {
                // Sent as a JS Date string, e.g. "Tue Jan 05 2027 10:00:00 GMT+0000 (Coordinated Universal Time)".
                if (TryParseResetHeader(resetValues.FirstOrDefault(), out var parsed))
                    reset = parsed;
            }

            return new MaxRequestPerHourException(message, limit, remaining, reset, retryAfter);
        }

        private static int ReadIntHeader(HttpResponseMessage response, string name)
        {
            return response.Headers.TryGetValues(name, out var values)
                && int.TryParse(values.FirstOrDefault(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
                ? number
                : 0;
        }
    }
}
