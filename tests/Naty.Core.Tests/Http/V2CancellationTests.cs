using FluentAssertions;
using Naty.Core.Enums;
using Naty.Core.Models;
using Naty.Core.Services;
using Naty.Core.V2;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    public class V2CancellationTests
    {
        private static NatyHttpClient Http(StubHandler h) =>
            new NatyHttpClient(new HttpClient(h) { BaseAddress = new Uri("http://localhost/") });

        private static NatySettings Settings(int retry) =>
            new NatySettings { BaseUrl = "http://localhost/", JwtToken = "t", Retry = retry };

        [Fact]
        public async Task PreCancelledToken_NoRequestIsSent()
        {
            var h = new StubHandler().Enqueue("{\"Successed\":true,\"data\":[]}");
            var queues = new QueueServiceFactory(ApiVersion.V2, Http(h), Settings(0));
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            Func<Task> act = () => queues.ListAsync(cts.Token);

            await act.Should().ThrowAsync<OperationCanceledException>();
            h.Requests.Should().BeEmpty();
        }

        [Fact]
        public async Task CancelDuringSlowDownWait_AbortsInsteadOfWaiting15Seconds()
        {
            var h = new StubHandler().Enqueue("{\"Successed\":false,\"error\":\"ERR_SLOW_DOWN\",\"message\":\"slow\"}");
            var users = new UserServiceFactory(ApiVersion.V2, Http(h), Settings(retry: 1));
            using var cts = new CancellationTokenSource();

            var task = users.ListAsync(cts.Token);
            await Task.Delay(200);
            cts.Cancel();
            var started = DateTime.UtcNow;
            Func<Task> act = () => task;

            await act.Should().ThrowAsync<OperationCanceledException>();
            (DateTime.UtcNow - started).Should().BeLessThan(TimeSpan.FromSeconds(5));
            h.Requests.Should().HaveCount(1);
        }

        [Fact]
        public async Task TokenReachesHttpClientForCampaignAndWhatsappCalls()
        {
            var h = new StubHandler().Enqueue("{\"Successed\":true,\"data\":{\"message\":\"ok\"}}");
            using var cts = new CancellationTokenSource();
            var whatsapps = new WhatsappServiceFactory(ApiVersion.V2, Http(h), Settings(0));

            var result = await whatsapps.StartConnectionAsync(Guid.NewGuid(), cts.Token);

            result.Message.Should().Be("ok");
            var received = h.Tokens.Should().ContainSingle().Subject;
            received.CanBeCanceled.Should().BeTrue();
        }

        [Fact]
        public async Task LangchainConfig_Cancelled_Throws()
        {
            var h = new StubHandler().Enqueue("{}");
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            Func<Task> act = () => Http(h).GetLangchainConfigAsync(cts.Token);

            await act.Should().ThrowAsync<OperationCanceledException>();
        }

        [Fact]
        public async Task WithoutToken_BehavesAsBefore()
        {
            var h = new StubHandler().Enqueue("{\"Successed\":true,\"data\":[]}");

            var channels = await new ChannelService(ApiVersion.V2, Http(h), Settings(0)).ListAsync();

            channels.Should().BeEmpty();
        }
    }
}
