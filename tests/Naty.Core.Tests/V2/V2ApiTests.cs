using FluentAssertions;
using Naty.Core.Exceptions;
using Naty.Core.Models;
using Naty.Core.Services;
using Naty.Core.Enums;
using Naty.Core.Tests.Http;
using Naty.Core.V2;
using Naty.Core.V2.Requests.UploadMedia;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.V2
{
    /// <summary>Wire-level tests for the V2 client: routes, verbs, payloads and the Response&lt;T&gt; wrapper.</summary>
    public class V2ApiTests
    {
        private static NatyHttpClient CreateHttp(StubHandler h) =>
            new NatyHttpClient(new HttpClient(h) { BaseAddress = new Uri("http://localhost/") });

        private static NatySettings Settings(int retry = 0) =>
            new NatySettings { BaseUrl = "http://localhost/", JwtToken = "t", Retry = retry };

        private static string Ok(string data) => $"{{\"Successed\":true,\"data\":{data}}}";

        [Theory]
        [InlineData("channels", "[{\"id\":\"11111111-1111-4111-8111-111111111111\",\"name\":\"c\"}]")]
        [InlineData("queues", "[]")]
        [InlineData("users", "[]")]
        [InlineData("whatsapps", "[]")]
        public async Task ListEndpoints_UseGetOnExpectedRoute(string route, string data)
        {
            var h = new StubHandler().Enqueue(Ok(data));
            var http = CreateHttp(h);

            var response = route switch
            {
                "channels" => (await http.ListChannelAsync()).Succeed,
                "queues" => (await http.ListQueuesAsync()).Succeed,
                "users" => (await http.ListUsersAsync()).Succeed,
                _ => (await http.ListWhatsappsAsync()).Succeed,
            };

            response.Should().BeTrue();
            h.Last.Method.Should().Be("GET");
            h.Last.Path.Should().Be($"/api/v2/{route}");
        }

        [Fact]
        public async Task CampaignLifecycle_UsesExpectedVerbsAndRoutes()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler().Enqueue(Ok("[]")).Enqueue(Ok("{}"));
            var http = CreateHttp(h);

            await http.GetCampaignSummaryAsync(id);
            await http.SuspendCampaignAsync(id);
            await http.StartCampaignAsync(id);
            await http.DeleteCampaignAsync(id);

            h.Requests.Select(r => $"{r.Method} {r.Path}").Should().Equal(
                $"GET /api/v2/campaigns/{id}",
                $"PATCH /api/v2/campaigns/{id}/suspend",
                $"PATCH /api/v2/campaigns/{id}/resume",
                $"DELETE /api/v2/campaigns/{id}");
        }

        [Fact]
        public async Task StartWhatsapp_PatchesStartRoute()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler().Enqueue(Ok("{\"message\":\"ok\"}"));

            var r = await CreateHttp(h).StartWhatsappConnectionAsync(id);

            h.Last.Method.Should().Be("PATCH");
            h.Last.Path.Should().Be($"/api/v2/whatsapps/start/{id}");
            r.Data.Message.Should().Be("ok");
        }

        [Fact]
        public async Task UploadMedias_SendsMultipartWithMediaField()
        {
            var h = new StubHandler().Enqueue(Ok("{}"));

            await CreateHttp(h).UploadMedias(new[]
            {
                new UploadMediasRequest { FileName = "a.png", FileContent = new MemoryStream(new byte[] { 1 }) }
            });

            h.Last.Method.Should().Be("POST");
            h.Last.Path.Should().Be("/api/v2/medias");
            h.Last.ContentType.Should().Be("multipart/form-data");
            h.Last.Body.Should().Contain("name=media");
        }

        [Fact]
        public async Task LangchainConfig_GetAndUpdate_UseRawPayload()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler()
                .Enqueue($"{{\"id\":\"{id}\",\"llmModel\":\"m1\",\"maxTokens\":512,\"rerankerEnabled\":true,\"toolsEnabled\":[\"a\"]}}")
                .Enqueue("{\"llmModel\":\"m2\"}");
            var sut = new NatyClient(ApiVersion.V2, Settings()).LangchainConfigService;
            // exercise the service through an injected HTTP client instead of the network
            var service = new Naty.Core.Services.V2.LangchainConfigService(CreateHttp(h));

            var cfg = await service.GetAsync();
            var updated = await service.UpdateAsync(new UpdateLangchainConfigRequest { LlmModel = "m2" });

            sut.Should().NotBeNull();
            cfg.Id.Should().Be(id);
            cfg.MaxTokens.Should().Be(512);
            cfg.ToolsEnabled.Should().Equal("a");
            updated.LlmModel.Should().Be("m2");
            h.Requests[0].Method.Should().Be("GET");
            h.Requests[1].Method.Should().Be("PUT");
            h.Requests[1].Path.Should().Be("/api/v2/config");
            h.Requests[1].Body.Should().Contain("\"llmModel\":\"m2\"").And.NotContain("maxTokens");
        }

        [Fact]
        public async Task LangchainConfig_OnHttpError_ThrowsWithBody()
        {
            var h = new StubHandler().Enqueue("{\"error\":\"ERR_NO_COMPANY_LANGCHAIN_CONFIG_FOUND\"}", HttpStatusCode.NotFound);

            Func<Task> act = () => CreateHttp(h).GetLangchainConfigAsync();

            (await act.Should().ThrowAsync<HttpRequestException>()).Which.Message
                .Should().Contain("404").And.Contain("ERR_NO_COMPANY_LANGCHAIN_CONFIG_FOUND");
        }

        [Fact]
        public async Task Services_MapRateLimitErrorToMaxRequestPerHourException()
        {
            var h = new StubHandler().Enqueue(_ =>
            {
                var r = StubHandler.Json("{\"Successed\":false,\"error\":\"ERR_MAX_REQUEST_PER_HOUR\",\"message\":\"too many\"}");
                r.Headers.TryAddWithoutValidation("X-Rate-Limit-Limit", "10");
                r.Headers.TryAddWithoutValidation("X-Rate-Limit-Remaining", "0");
                r.Headers.TryAddWithoutValidation("X-Rate-Limit-Reset", "Tue Jan 05 2027 10:00:00 GMT+0000");
                return r;
            });
            var queues = new QueueServiceFactory(ApiVersion.V2, CreateHttp(h), Settings());

            Func<Task> act = () => queues.ListAsync();

            var ex = (await act.Should().ThrowAsync<MaxRequestPerHourException>()).Which;
            ex.Limit.Should().Be(10);
            ex.Reset.Should().Be(new DateTime(2027, 1, 5, 10, 0, 0, DateTimeKind.Utc));
        }

        [Fact]
        public async Task QueueServiceFactory_ListWithOptions_DelegatesInsteadOfRecursing()
        {
            // Regression: the factory used to call itself (stack overflow).
            var h = new StubHandler().Enqueue(Ok("[]"));
            var queues = new QueueServiceFactory(ApiVersion.V2, CreateHttp(h), Settings());

            var result = await queues.ListAsync(new RequestOptions { RetryAttempt = 0 });

            result.Should().BeEmpty();
            h.Requests.Should().HaveCount(1);
        }
    }
}
