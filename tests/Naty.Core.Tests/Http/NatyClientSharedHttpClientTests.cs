using FluentAssertions;
using Naty.Core.Enums;
using Naty.Core.Models;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    public class NatyClientSharedHttpClientTests
    {
        private static NatySettings Settings() =>
            new NatySettings { BaseUrl = "https://api.example.com/", JwtToken = "tok", Retry = 0 };

        [Fact]
        public async Task SharedHttpClient_IsUsedByV2AndV3_AndGetsBaseAddressAndToken()
        {
            var handler = new StubHandler()
                .Enqueue("{\"Successed\":true,\"data\":[]}")
                .Enqueue("{\"data\":{\"version\":\"3\",\"status\":\"OK\"}}");
            var shared = new HttpClient(handler);

            var client = new NatyClient(ApiVersion.V2, Settings(), shared);
            var queues = await client.QueueService.ListAsync();
            var health = await client.V3.GetHealthAsync();

            queues.Should().BeEmpty();
            health.Status.Should().Be("OK");
            handler.Requests.Select(r => r.Path).Should().Equal("/api/v2/queues", "/api/v3");
            shared.BaseAddress.Should().Be(new Uri("https://api.example.com/"));
            shared.DefaultRequestHeaders.Authorization.Parameter.Should().Be("tok");
        }

        [Fact]
        public void SharedHttpClient_KeepsExistingBaseAddressAndAuthorization()
        {
            var shared = new HttpClient(new StubHandler()) { BaseAddress = new Uri("https://custom/") };
            shared.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "mine");

            _ = new NatyClient(ApiVersion.V2, Settings(), shared);

            shared.BaseAddress.Should().Be(new Uri("https://custom/"));
            shared.DefaultRequestHeaders.Authorization.Parameter.Should().Be("mine");
        }

        [Fact]
        public void SharedHttpClient_Null_Throws()
        {
            Action act = () => _ = new NatyClient(ApiVersion.V2, Settings(), (HttpClient)null);

            act.Should().Throw<ArgumentNullException>();
        }
    }
}
