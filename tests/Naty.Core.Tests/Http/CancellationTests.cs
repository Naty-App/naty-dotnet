using FluentAssertions;
using Moq;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using Naty.Core.V3;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    public class CancellationTests
    {
        private static V3HttpClient Http(StubHandler h, int retries = 1) =>
            new V3HttpClient(
                new HttpClient(h) { BaseAddress = new Uri("http://localhost/") },
                null,
                new V3HttpClientOptions { MaxRetries = retries, DefaultRetryDelay = TimeSpan.FromSeconds(30) });

        [Fact]
        public async Task PreCancelledToken_ThrowsAndSendsNothing()
        {
            var h = new StubHandler().Enqueue("{\"data\":{}}");
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            Func<Task> act = () => new UsageService(Http(h)).GetAsync(cts.Token);

            await act.Should().ThrowAsync<OperationCanceledException>();
            h.Requests.Should().BeEmpty();
        }

        [Fact]
        public async Task CancelDuringRetryDelay_AbortsPromptly()
        {
            var h = new StubHandler().Enqueue(_ => StubHandler.Json("{\"error\":{\"message\":\"slow\"}}", (HttpStatusCode)429));
            using var cts = new CancellationTokenSource();
            var task = new UsageService(Http(h)).GetAsync(cts.Token);

            await Task.Delay(150);
            cts.Cancel();
            var started = DateTime.UtcNow;
            Func<Task> act = () => task;

            await act.Should().ThrowAsync<OperationCanceledException>();
            (DateTime.UtcNow - started).Should().BeLessThan(TimeSpan.FromSeconds(5));
            h.Requests.Should().HaveCount(1);
        }

        [Fact]
        public async Task ServiceForwardsTokenToHttpClient()
        {
            var client = new Mock<IV3HttpClient>();
            using var cts = new CancellationTokenSource();
            client.Setup(c => c.GetAsync<UserInfoV3>(It.IsAny<string>(), null, cts.Token)).ReturnsAsync(new UserInfoV3());

            await new UserServiceV3(client.Object).GetAsync(Guid.NewGuid(), cts.Token);

            client.Verify(c => c.GetAsync<UserInfoV3>(It.IsAny<string>(), null, cts.Token), Times.Once);
        }

        [Fact]
        public async Task NoToken_StillWorksAsBefore()
        {
            var h = new StubHandler().Enqueue("{\"data\":{\"messages\":{\"used\":1,\"limit\":2}}}");

            var usage = await new UsageService(Http(h)).GetAsync();

            usage.Used.Should().Be(1);
        }
    }
}
