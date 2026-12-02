using Microsoft.Extensions.Logging;
using Naty.Core.Exceptions;
using Naty.Core.Models;
using Naty.Core.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Naty.Core.Services.Inside
{
    public sealed class InsideIntegrationService : IInsideIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<InsideIntegrationService> _logger;

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
        };

        public InsideIntegrationService(Uri baseUrl, string token)
            : this(baseUrl, token, null)
        {
        }

        public InsideIntegrationService(Uri baseUrl, string token, ILogger<InsideIntegrationService> logger)
        {
            _logger = logger;
            _httpClient = new HttpClient { BaseAddress = baseUrl };
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        /// <summary>Uses a caller-supplied <see cref="HttpClient"/> (e.g. from IHttpClientFactory). BaseAddress and Authorization must already be configured.</summary>
        public InsideIntegrationService(HttpClient httpClient, ILogger<InsideIntegrationService> logger = null)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger;
        }

        public Task<IEnumerable<InsideTemplateInfo>> ListTemplatesAsync(InsideTemplateListRequest request)
        {
            return PostMultipartAsync<IEnumerable<InsideTemplateInfo>>(
                "webhook/consultar-templates",
                BuildTemplateListContent(request));
        }

        public Task<InsideMessageResponse> SendTemplateAsync(InsideTemplateMessageRequest request)
        {
            return PostMultipartAsync<InsideMessageResponse>(
                "webhook/enviarmensagem",
                BuildTemplateMessageContent(request));
        }

        public Task<InsideMessageResponse> SendMessageAsync(InsideFreeMessageRequest request)
        {
            return PostMultipartAsync<InsideMessageResponse>(
                "webhook/mensagens",
                BuildFreeMessageContent(request));
        }

        private MultipartFormDataContent BuildTemplateListContent(InsideTemplateListRequest request)
        {
            var content = new MultipartFormDataContent();
            AddCommonRouting(content, request);
            return content;
        }

        private MultipartFormDataContent BuildTemplateMessageContent(InsideTemplateMessageRequest request)
        {
            var content = new MultipartFormDataContent();
            AddCommonMessageFields(content, request);
            AddString(content, "nome_template", request.TemplateName);
            AddJson(content, "variaveis", request.Variables);
            AddFile(content, "nome_arquivo", request.File);
            return content;
        }

        private MultipartFormDataContent BuildFreeMessageContent(InsideFreeMessageRequest request)
        {
            var content = new MultipartFormDataContent();
            AddCommonMessageFields(content, request);
            AddString(content, "mensagem", request.Message);
            if (request.SessionControl.HasValue)
                AddString(content, "controle_sessao", request.SessionControl.Value.ToString());
            AddFile(content, "files", request.File);
            return content;
        }

        private static void AddCommonMessageFields(MultipartFormDataContent content, InsideMessageRequestBase request)
        {
            AddCommonRouting(content, request);
            AddString(content, "numero", request.Number);
            AddString(content, "id_fila", request.QueueId);
            AddString(content, "id_usuario", request.UserId);
            AddJson(content, "contato", request.Contact);
        }

        private static void AddCommonRouting(MultipartFormDataContent content, InsideTemplateListRequest request)
        {
            AddString(content, "canal_id", request.ChannelId);
            AddString(content, "plataforma_id", request.WhatsappId);
            AddString(content, "atendimento_id", request.ExternalIntegrationId);
        }

        private static void AddString(MultipartFormDataContent content, string name, string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            content.Add(new StringContent(value, Encoding.UTF8), name);
        }

        private static void AddJson<T>(MultipartFormDataContent content, string name, T value)
        {
            if (value == null)
                return;

            AddString(content, name, JsonSerializer.Serialize(value, JsonOptions));
        }

        private static void AddFile(MultipartFormDataContent content, string fieldName, InsideFile file)
        {
            if (file?.Content == null)
                return;

            var fileContent = new StreamContent(file.Content);
            if (!string.IsNullOrEmpty(file.ContentType))
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType);

            content.Add(fileContent, fieldName, file.FileName ?? "file");
        }

        private async Task<T> PostMultipartAsync<T>(string path, MultipartFormDataContent content) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = content
            };
            var sw = Stopwatch.StartNew();

            try
            {
                _logger?.LogDebug("[POST] {Path}: sending Inside multipart request", path);
                var response = await _httpClient.SendAsync(request);
                sw.Stop();
                _logger?.LogDebug("[POST] {Path}: {StatusCode} ({ElapsedMs}ms)",
                    path,
                    (int)response.StatusCode,
                    sw.ElapsedMilliseconds);

                var json = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    ThrowInsideError(response, json);

                var result = JsonSerializer.Deserialize<T>(json, JsonOptions);
                if (result == null)
                    throw new InsideIntegrationException((int)response.StatusCode, "ERR_INVALID_RESPONSE", "Invalid Inside response.", null);

                return result;
            }
            catch (HttpRequestException httpEx)
            {
                throw new NatyHttpRequestException(request, httpEx);
            }
            finally
            {
                content.Dispose();
            }
        }

        private static void ThrowInsideError(HttpResponseMessage response, string json)
        {
            InsideErrorResponse error = null;
            try
            {
                error = JsonSerializer.Deserialize<InsideErrorResponse>(json, JsonOptions);
            }
            catch
            {
                // ignore deserialization failures
            }

            var statusCode = (int)response.StatusCode;
            var message = error?.Message ?? response.ReasonPhrase ?? $"HTTP {statusCode}";
            throw new InsideIntegrationException(statusCode, error?.Error, message, error?.Data);
        }
    }
}
