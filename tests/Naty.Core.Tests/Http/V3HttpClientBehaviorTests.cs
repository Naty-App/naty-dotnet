using FluentAssertions;
using Naty.Core.Exceptions;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using Naty.Core.V3;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    public class V3HttpClientBehaviorTests
    {
        private static V3HttpClient Create(StubHandler h, int maxRetries = 1, double maxDelaySeconds = 60) =>
            new V3HttpClient(
                new HttpClient(h) { BaseAddress = new Uri("http://localhost/") },
                null,
                new V3HttpClientOptions
                {
                    MaxRetries = maxRetries,
                    MaxRetryDelay = TimeSpan.FromSeconds(maxDelaySeconds),
                    DefaultRetryDelay = TimeSpan.FromMilliseconds(10),
                });

        private static HttpResponseMessage RateLimited(string retryAfter = null)
        {
            var r = StubHandler.Json("{\"requestId\":\"r1\",\"message\":\"slow down\"}", (HttpStatusCode)429);
            r.Headers.TryAddWithoutValidation("X-Rate-Limit-Limit", "100");
            r.Headers.TryAddWithoutValidation("X-Rate-Limit-Remaining", "0");
            if (retryAfter != null) r.Headers.TryAddWithoutValidation("X-Rate-Limit-Retry-After", retryAfter);
            return r;
        }

        [Fact]
        public async Task Get_On429_RetriesAndSucceeds()
        {
            var h = new StubHandler()
                .Enqueue(_ => RateLimited())
                .Enqueue("{\"data\":{\"version\":\"3\",\"status\":\"OK\"}}");

            var health = await Create(h).GetAsync<HealthInfo>("api/v3", null);

            health.Status.Should().Be("OK");
            h.Requests.Should().HaveCount(2);
        }

        [Fact]
        public async Task Post_On429_ResendsTheBody()
        {
            var h = new StubHandler()
                .Enqueue(_ => RateLimited())
                .Enqueue("{\"data\":{\"id\":\"" + Guid.NewGuid() + "\"}}", HttpStatusCode.Created);

            await Create(h).PostAsync<object, TagInfo>("api/v3/tags", new { name = "vip" });

            h.Requests.Should().HaveCount(2);
            h.Requests[0].Body.Should().Be(h.Requests[1].Body).And.Contain("vip");
        }

        [Fact]
        public async Task On429_ExceptionCarriesRateLimitHeaders()
        {
            var h = new StubHandler().Enqueue(_ => RateLimited("30"));

            Func<Task> act = () => Create(h, maxRetries: 0).GetAsync<HealthInfo>("api/v3", null);

            var ex = (await act.Should().ThrowAsync<MaxRequestPerHourException>()).Which;
            ex.Limit.Should().Be(100);
            ex.Remaining.Should().Be(0);
            ex.RetryAfter.Should().Be(TimeSpan.FromSeconds(30));
            h.Requests.Should().HaveCount(1);
        }

        [Fact]
        public async Task On429_WhenRetryAfterExceedsMaxDelay_DoesNotRetry()
        {
            var h = new StubHandler().Enqueue(_ => RateLimited("120"));

            Func<Task> act = () => Create(h, maxRetries: 3, maxDelaySeconds: 5).GetAsync<HealthInfo>("api/v3", null);

            await act.Should().ThrowAsync<MaxRequestPerHourException>();
            h.Requests.Should().HaveCount(1);
        }

        [Fact]
        public async Task On429_StopsAfterMaxRetries()
        {
            var h = new StubHandler().Enqueue(_ => RateLimited());

            Func<Task> act = () => Create(h, maxRetries: 2).GetAsync<HealthInfo>("api/v3", null);

            await act.Should().ThrowAsync<MaxRequestPerHourException>();
            h.Requests.Should().HaveCount(3);
        }

        [Fact]
        public async Task Upload_IsNotRetriedOn429()
        {
            var h = new StubHandler().Enqueue(_ => RateLimited());
            var items = new[] { new MediaUploadItem("a.txt", new MemoryStream(Encoding.UTF8.GetBytes("x")), "text/plain") };

            Func<Task> act = () => Create(h, maxRetries: 3).UploadAsync<object>("api/v3/medias", items);

            await act.Should().ThrowAsync<MaxRequestPerHourException>();
            h.Requests.Should().HaveCount(1);
        }

        [Fact]
        public async Task NonRateLimitError_IsNotRetriedAndMapsToApiException()
        {
            var h = new StubHandler().Enqueue("{\"requestId\":\"abc\",\"message\":\"not found\"}", HttpStatusCode.NotFound);

            Func<Task> act = () => Create(h).GetAsync<HealthInfo>("api/v3/x", null);

            var ex = (await act.Should().ThrowAsync<NatyApiV3Exception>()).Which;
            ex.StatusCode.Should().Be(404);
            ex.RequestId.Should().Be("abc");
            h.Requests.Should().HaveCount(1);
        }

        [Fact]
        public async Task BodylessPatch_SendsNoContent()
        {
            var h = new StubHandler().Enqueue("{\"data\":{}}");

            await Create(h).PatchAsync<object>("api/v3/campaigns/1/suspend", null);

            h.Last.Method.Should().Be("PATCH");
            h.Last.HasContent.Should().BeFalse();
        }

        [Fact]
        public async Task Query_SkipsNullValuesAndEscapes()
        {
            var h = new StubHandler().Enqueue("{\"data\":{}}");

            await Create(h).GetAsync<HealthInfo>("api/v3/x", new System.Collections.Generic.Dictionary<string, string>
            {
                ["a"] = "b c",
                ["skip"] = null,
                ["z"] = "1",
            });

            h.Last.Path.Should().Be("/api/v3/x?a=b%20c&z=1");
        }

        [Fact]
        public async Task NatyClientV3_GetHealthAsync_CallsApiRoot()
        {
            var h = new StubHandler().Enqueue("{\"data\":{\"version\":\"3\",\"status\":\"OK\"}}");

            var health = await new NatyClientV3(Create(h)).GetHealthAsync();

            health.Version.Should().Be("3");
            h.Last.Path.Should().Be("/api/v3");
        }

        [Fact]
        public async Task SendMessage_ParsesNumericAckFromApi()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler().Enqueue(
                $"{{\"data\":{{\"messageId\":\"{id}\",\"ticketId\":\"{Guid.NewGuid()}\",\"body\":\"oi\",\"fromMe\":true,\"ack\":1,\"ackLabel\":\"sent\",\"createdAt\":\"2026-01-01T10:00:00.000Z\",\"number\":\"5511\"}}}}",
                HttpStatusCode.Created);

            var msg = await new MessageServiceV3(Create(h)).SendAsync(new SendMessageRequestV3 { TicketId = Guid.NewGuid(), Body = "oi" });

            msg.MessageId.Should().Be(id);
            msg.Ack.Should().Be(1);
            msg.AckLabel.Should().Be("sent");
            msg.Number.Should().Be("5511");
            h.Last.Body.Should().Contain("\"ticketId\"").And.Contain("\"body\"");
        }
    }
}
