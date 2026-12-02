using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.V2.Requests.Commons;
using Naty.Core.V2.Requests.CreateCampaign;
using Naty.Core.V2.Requests.CreateCampaignInstantly;
using Naty.Core.V2.Requests.DeleteCampaign;
using Naty.Core.V2.Requests.GetCampaignSummary;
using Naty.Core.V2.Requests.ListChannel;
using Naty.Core.V2.Requests.ListQueues;
using Naty.Core.V2.Requests.ListUsers;
using Naty.Core.V2.Requests.ListWhatsapp;
using Naty.Core.V2.Requests.SendMessage;
using Naty.Core.V2.Requests.SendMessageInstatly;
using Naty.Core.V2.Requests.StartCampaign;
using Naty.Core.V2.Requests.StartWhatsapp;
using Naty.Core.V2.Requests.SuspendCampaign;
using Naty.Core.V2.Requests.UploadMedia;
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
using System.Threading.Tasks;

namespace Naty.Core.V2
{
    public sealed class NatyHttpClient : INatyHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<NatyHttpClient> _logger;
        private readonly bool _ownsHttpClient = true;
        private static readonly JsonSerializerOptions IgnoreNullOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public NatyHttpClient(Uri baseURL) : this(baseURL, string.Empty, null)
        {
        }

        public NatyHttpClient(Uri baseURL, string jwtToken) : this(baseURL, jwtToken, null)
        {
        }

        public NatyHttpClient(Uri baseURL, string jwtToken, ILogger<NatyHttpClient> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient()
            {
                BaseAddress = baseURL
            };
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", jwtToken);

            _logger?.LogInformation("NatyHttpClient initialized with base URL: {BaseUrl}", baseURL);
        }

        /// <summary>Uses a caller-supplied <see cref="HttpClient"/> (e.g. from IHttpClientFactory). BaseAddress and Authorization must already be configured.</summary>
        public NatyHttpClient(HttpClient httpClient, ILogger<NatyHttpClient> logger = null)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger;
            _ownsHttpClient = false;
        }

        private void EnsureValidResponse(HttpResponseMessage response)
        {
            _logger?.LogDebug("[{Method}] - {Uri}: Response Status {StatusCode}",
                response.RequestMessage.Method.Method,
                response.RequestMessage.RequestUri,
                (int)response.StatusCode);

            if ((int)response.StatusCode >= 200 && (int)response.StatusCode <= 300)
                return;

            if (response.StatusCode == 0)
            {
                _logger?.LogError("Status code response invalid: 0");
                throw new Exception("Status code response invalid: 0");
            }
        }

        private async Task<Response<T>> ProcessResult<T>(HttpResponseMessage response) where T : class
        {
            var result = JsonSerializer.Deserialize<Response<T>>(await response.Content.ReadAsStringAsync());

            if (!response.Headers.Contains("X-Rate-Limit-Limit"))
            {
                return result;
            }

            int.TryParse(response.Headers.GetValues("X-Rate-Limit-Limit").FirstOrDefault(), out int limit);
            int.TryParse(response.Headers.GetValues("X-Rate-Limit-Remaining").FirstOrDefault(), out int remaining);

            var dateString = response.Headers.GetValues("X-Rate-Limit-Reset").FirstOrDefault();
            var reset = DateTime.ParseExact(
                dateString.Replace("GMT+0000", "GMT+00:00"), // Adjust to valid timezone format
                "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal // Interpret as UTC
            );

            result.Limiter = new RateLimiterInfo(limit, remaining, reset);

            return result;
        }

        private async Task<HttpResponseMessage> SendRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                _logger?.LogDebug("[{Method}] - {Uri}: Sending request",
                    request.Method.Method,
                    request.RequestUri);

                return await _httpClient.SendAsync(request, cancellationToken);
            }
            finally
            {
                stopwatch.Stop();
                _logger?.LogDebug("[{Method}] - {Uri}: Elapsed Time {ElapsedMs} ms",
                    request.Method.Method,
                    request.RequestUri,
                    stopwatch.ElapsedMilliseconds);
            }
        }

        /// <summary>Sends the request and maps the V2 <c>Response&lt;T&gt;</c> wrapper, translating transport errors.</summary>
        private async Task<Response<T>> ExecuteAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken) where T : class
        {
            try
            {
                using (request)
                using (var response = await SendRequestAsync(request, cancellationToken))
                {
                    EnsureValidResponse(response);

                    return await ProcessResult<T>(response);
                }
            }
            catch (HttpRequestException httpEx) when (!(httpEx is NatyHttpRequestException))
            {
                throw new NatyHttpRequestException(request, httpEx);
            }
        }

        public async Task<Response<CreateCampaignResponse>> CreateCampaignAsync(CreateCampaignRequest campaign, CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/v2/campaigns");
            request.Content = new StringContent(JsonSerializer.Serialize(campaign, new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true
            }), Encoding.UTF8, "application/json");
            return await ExecuteAsync<CreateCampaignResponse>(request, cancellationToken);
        }

        public async Task<Response<GetCampaignSummaryResponse[]>> GetCampaignSummaryAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            var requestUri = "api/v2/campaigns/{campaignId}".Replace("{campaignId}", campaignId.ToString());
            var request = new HttpRequestMessage(HttpMethod.Get, requestUri);

            return await ExecuteAsync<GetCampaignSummaryResponse[]>(request, cancellationToken);
        }

        public async Task<Response<ListChannelResponse[]>> ListChannelAsync(CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/channels");
            return await ExecuteAsync<ListChannelResponse[]>(request, cancellationToken);
        }

        public async Task<Response<ListQueuesRequest[]>> ListQueuesAsync(CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/queues");
            return await ExecuteAsync<ListQueuesRequest[]>(request, cancellationToken);
        }

        public async Task<Response<ListUsersResponse[]>> ListUsersAsync(CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/users");
            return await ExecuteAsync<ListUsersResponse[]>(request, cancellationToken);
        }

        public async Task<Response<ListWhatsappResponse[]>> ListWhatsappsAsync(CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/whatsapps");
            return await ExecuteAsync<ListWhatsappResponse[]>(request, cancellationToken);
        }

        public async Task<Response<StartCampaignResponse>> StartCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            var requestUri = "api/v2/campaigns/{campaignId}/resume";
            requestUri = requestUri.Replace("{campaignId}", campaignId.ToString());
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), requestUri);

            return await ExecuteAsync<StartCampaignResponse>(request, cancellationToken);
        }

        public async Task<Response<SendMessageResponse[]>> SendMessageAsync(SendMessageRequest message, CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/v2/messages");
            request.Content = new StringContent(JsonSerializer.Serialize(message), Encoding.UTF8, "application/json");
            return await ExecuteAsync<SendMessageResponse[]>(request, cancellationToken);
        }

        public async Task<Response<SendMessageInstatlyResponse[]>> SendMessageInstatlyAsync(SendMessageInstatlyRequest message, CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/v2/messages/instantly");
            request.Content = new StringContent(JsonSerializer.Serialize(message), Encoding.UTF8, "application/json");
            return await ExecuteAsync<SendMessageInstatlyResponse[]>(request, cancellationToken);
        }

        public async Task<Response<SuspendCampaignResponse>> SuspendCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            var requestUri = "api/v2/campaigns/{campaignId}/suspend";
            requestUri = requestUri.Replace("{campaignId}", campaignId.ToString());
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), requestUri);

            return await ExecuteAsync<SuspendCampaignResponse>(request, cancellationToken);
        }

        public async Task<Response<UploadMediasResponse>> UploadMedias(IEnumerable<UploadMediasRequest> medias, CancellationToken cancellationToken = default)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, "api/v2/medias"))
            {
                var content = new MultipartFormDataContent();
                foreach (var media in medias)
                {
                    content.Add(new StreamContent(media.FileContent), "media", media.FileName);
                }
                request.Content = content;
                var response = await SendRequestAsync(request, cancellationToken);
                EnsureValidResponse(response);

                return await ProcessResult<UploadMediasResponse>(response);
            }
        }

        public async Task<Response<CreateCampaignInstantlyResponse>> CreateCampaignInstantlyAsync(CreateCampaignRequest campaign, CancellationToken cancellationToken = default)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/v2/campaigns/instantly");
            request.Content = new StringContent(JsonSerializer.Serialize(campaign, new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true
            }), Encoding.UTF8, "application/json");
            return await ExecuteAsync<CreateCampaignInstantlyResponse>(request, cancellationToken);
        }

        public async Task<Response<DeleteCampaignResponse>> DeleteCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            var requestUri = "api/v2/campaigns/{campaignId}";
            requestUri = requestUri.Replace("{campaignId}", campaignId.ToString());
            var request = new HttpRequestMessage(HttpMethod.Delete, requestUri);

            return await ExecuteAsync<DeleteCampaignResponse>(request, cancellationToken);
        }

        public async Task<Response<StartWhatsappResponse>> StartWhatsappConnectionAsync(Guid whatsappId, CancellationToken cancellationToken = default)
        {
            var requestUri = "api/v2/whatsapps/start/{whatsappId}";
            requestUri = requestUri.Replace("{whatsappId}", whatsappId.ToString());
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), requestUri);

            return await ExecuteAsync<StartWhatsappResponse>(request, cancellationToken);
        }

        public async Task<Naty.Core.Models.LangchainConfigResponse> GetLangchainConfigAsync(CancellationToken cancellationToken = default)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, "api/v2/config"))
            {
                return await SendRawAsync<Naty.Core.Models.LangchainConfigResponse>(request, cancellationToken);
            }
        }

        public async Task<Naty.Core.Models.LangchainConfigResponse> UpdateLangchainConfigAsync(Naty.Core.Models.UpdateLangchainConfigRequest config, CancellationToken cancellationToken = default)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Put, "api/v2/config"))
            {
                request.Content = new StringContent(JsonSerializer.Serialize(config, IgnoreNullOptions), Encoding.UTF8, "application/json");
                return await SendRawAsync<Naty.Core.Models.LangchainConfigResponse>(request, cancellationToken);
            }
        }

        private async Task<T> SendRawAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken) where T : class
        {
            try
            {
                using (var response = await SendRequestAsync(request, cancellationToken))
                {
                    var body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new NatyHttpRequestException(
                            $"[{request.Method.Method}] - {request.RequestUri}: HTTP {(int)response.StatusCode} {body}");
                    }

                    return string.IsNullOrWhiteSpace(body) ? null : JsonSerializer.Deserialize<T>(body);
                }
            }
            catch (HttpRequestException httpEx) when (!(httpEx is NatyHttpRequestException))
            {
                throw new NatyHttpRequestException(request, httpEx);
            }
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
                _httpClient?.Dispose();
        }
    }
}
