using FluentAssertions;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using Naty.Core.Tests.Http;
using Naty.Core.V3;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.V3.Services
{
    /// <summary>Wire-level tests for the V3 services that had no coverage (paths, verbs, bodies, parsing).</summary>
    public class RemainingV3ServicesTests
    {
        private static V3HttpClient Create(StubHandler h) =>
            new V3HttpClient(new HttpClient(h) { BaseAddress = new Uri("http://localhost/") });

        private const string Page = "{\"data\":[{\"id\":\"11111111-1111-4111-8111-111111111111\",\"name\":\"x\"}],\"pagination\":{\"total\":1,\"limit\":10,\"page\":1}}";

        [Fact]
        public async Task Channels_ListAndGet()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler().Enqueue(Page).Enqueue($"{{\"data\":{{\"id\":\"{id}\"}}}}");
            var sut = new ChannelServiceV3(Create(h));

            var list = await sut.ListAsync(new PaginationRequest { Page = 1, Limit = 10 });
            var one = await sut.GetAsync(id);

            list.Pagination.Total.Should().Be(1);
            h.Requests[0].Path.Should().StartWith("/api/v3/channels?");
            h.Requests[1].Path.Should().Be($"/api/v3/channels/{id}");
            one.Id.Should().Be(id);
        }

        [Fact]
        public async Task Queues_ListAndGet()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler().Enqueue(Page).Enqueue($"{{\"data\":{{\"id\":\"{id}\"}}}}");
            var sut = new QueueServiceV3(Create(h));

            await sut.ListAsync(new QueueFilter());
            var one = await sut.GetAsync(id);

            h.Requests[1].Path.Should().Be($"/api/v3/queues/{id}");
            one.Id.Should().Be(id);
        }

        [Fact]
        public async Task Users_ListAndGet()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler().Enqueue(Page).Enqueue($"{{\"data\":{{\"id\":\"{id}\",\"email\":\"a@b.c\"}}}}");
            var sut = new UserServiceV3(Create(h));

            var list = await sut.ListAsync(new UserFilter());
            var one = await sut.GetAsync(id);

            list.Data.Should().HaveCount(1);
            one.Email.Should().Be("a@b.c");
        }

        [Fact]
        public async Task Usage_Get()
        {
            var h = new StubHandler().Enqueue("{\"data\":{\"used\":5,\"limit\":100,\"subscriptionStatus\":\"active\"}}");

            var usage = await new UsageService(Create(h)).GetAsync();

            h.Last.Path.Should().Be("/api/v3/usage");
            usage.Used.Should().Be(5);
            usage.Limit.Should().Be(100);
        }

        [Fact]
        public async Task ChatFlow_Trigger_PostsCamelCaseBody()
        {
            var flow = Guid.NewGuid();
            var wa = Guid.NewGuid();
            var h = new StubHandler().Enqueue("{\"data\":{}}");

            await new ChatFlowService(Create(h)).TriggerAsync(flow, wa, "5511999999999");

            h.Last.Method.Should().Be("POST");
            h.Last.Path.Should().Be($"/api/v3/chatflow/{flow}/webhook");
            h.Last.Body.Should().Contain("\"whatsappId\"").And.Contain("\"number\":\"5511999999999\"");
        }

        [Fact]
        public async Task Medias_UploadUsesMediaFieldName_GetAndDelete()
        {
            var h = new StubHandler()
                .Enqueue("{\"data\":[{\"mediaKey\":\"k1\"}]}", System.Net.HttpStatusCode.Created)
                .Enqueue("{\"data\":{\"mediaKey\":\"k1\"}}")
                .Enqueue(new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.NoContent) is var r ? (_ => r) : null);
            var sut = new MediaService(Create(h));

            var uploaded = await sut.UploadAsync(new[] { new MediaUploadItem("a.png", new MemoryStream(new byte[] { 1 }), "image/png") });
            var got = await sut.GetAsync("k1");
            await sut.DeleteAsync("k1");

            h.Requests[0].Body.Should().Contain("name=media");
            h.Requests[1].Path.Should().Be("/api/v3/medias/k1");
            h.Requests[2].Method.Should().Be("DELETE");
            uploaded.Should().HaveCount(1);
            got.Should().NotBeNull();
        }
    }
}
