using FluentAssertions;
using Naty.Core.Exceptions;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using Naty.Core.V2;
using Naty.Core.V3;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    public class ReviewFixesTests
    {
        private static V3HttpClient Http(StubHandler h) =>
            new V3HttpClient(new HttpClient(h) { BaseAddress = new Uri("http://localhost/") });

        [Fact]
        public async Task Error_WithPlainStringDetails_KeepsCodeMessageAndRequestId()
        {
            var h = new StubHandler().Enqueue(
                "{\"requestId\":\"abc\",\"error\":{\"code\":\"VALIDATION_ERROR\",\"message\":\"bad\",\"details\":[\"name required\"]}}",
                HttpStatusCode.BadRequest);

            Func<Task> act = () => new UsageService(Http(h)).GetAsync();

            var ex = (await act.Should().ThrowAsync<NatyApiV3Exception>()).Which;
            ex.RequestId.Should().Be("abc");
            ex.Code.Should().Be("VALIDATION_ERROR");
            ex.Details.Single().Message.Should().Be("name required");
        }

        [Fact]
        public async Task Error_WithObjectWithoutMessage_StillParses()
        {
            var h = new StubHandler().Enqueue(
                "{\"requestId\":\"abc\",\"error\":{\"code\":\"X\",\"message\":\"m\",\"details\":[{\"field\":\"a\"}]}}",
                HttpStatusCode.BadRequest);

            Func<Task> act = () => new UsageService(Http(h)).GetAsync();

            (await act.Should().ThrowAsync<NatyApiV3Exception>()).Which.Details.Single().Field.Should().Be("a");
        }

        [Fact]
        public async Task EmptyAcceptedBody_DoesNotThrowForDelete()
        {
            var h = new StubHandler().Enqueue(_ => new HttpResponseMessage(HttpStatusCode.Accepted));

            var result = await new UserServiceV3(Http(h)).DeleteAsync(Guid.NewGuid());

            result.Should().BeNull();
        }

        [Fact]
        public async Task NullJsonBody_DoesNotThrowNullReference()
        {
            var h = new StubHandler().Enqueue("null");

            var usage = await new UsageService(Http(h)).GetAsync();

            usage.Should().BeNull();
        }

        [Fact]
        public async Task EmptyListBody_ReturnsEmptyPage()
        {
            var h = new StubHandler().Enqueue(_ => new HttpResponseMessage(HttpStatusCode.OK));

            var page = await new TagService(Http(h)).ListAsync(new TagFilter());

            page.Data.Should().BeEmpty();
        }

        [Theory]
        [InlineData("Tue Jan 05 2027 10:00:00 GMT+0000", 2027, 1, 5, 10)]
        [InlineData("Tue Jan 05 2027 10:00:00 GMT+0000 (Coordinated Universal Time)", 2027, 1, 5, 10)]
        [InlineData("Tue Jan 5 2027 07:00:00 GMT-0300 (Brasilia Standard Time)", 2027, 1, 5, 10)]
        public void ResetHeader_ParsesJsDateVariants(string raw, int y, int mo, int d, int hourUtc)
        {
            V3HttpClient.TryParseResetHeader(raw, out var utc).Should().BeTrue();
            utc.Should().Be(new DateTime(y, mo, d, hourUtc, 0, 0, DateTimeKind.Utc));
        }

        [Fact]
        public void ResetHeader_Garbage_ReturnsFalse()
        {
            V3HttpClient.TryParseResetHeader("not a date", out _).Should().BeFalse();
        }

        [Fact]
        public async Task MessageInfo_IdAndMessageIdFallBackToEachOther()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler().Enqueue($"{{\"data\":{{\"messageId\":\"{id}\",\"body\":\"oi\"}}}}", HttpStatusCode.Created);

            var sent = await new MessageServiceV3(Http(h)).SendAsync(new SendMessageRequestV3 { TicketId = Guid.NewGuid(), Body = "oi" });

            sent.Id.Should().Be(id);
            sent.MessageId.Should().Be(id);
            new MessageInfoV3 { Id = id }.MessageId.Should().Be(id);
        }

        [Fact]
        public async Task V2Client_DoesNotDisposeInjectedHttpClient()
        {
            var handler = new StubHandler();
            var injected = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };

            new NatyHttpClient(injected).Dispose();

            Func<Task> act = () => injected.GetAsync("x");
            await act.Should().NotThrowAsync<ObjectDisposedException>();
        }

        [Fact]
        public async Task V2Config_EmptyBody_ReturnsNull()
        {
            var h = new StubHandler().Enqueue(_ => new HttpResponseMessage(HttpStatusCode.OK));
            var http = new NatyHttpClient(new HttpClient(h) { BaseAddress = new Uri("http://localhost/") });

            (await http.GetLangchainConfigAsync()).Should().BeNull();
        }

        [Fact]
        public void Tickets_AliasIdsAreNotSerialized()
        {
            var json = System.Text.Json.JsonSerializer.Serialize(new TicketInfo { ContactId = Guid.NewGuid() });

            json.Should().NotContain("ContactId");
        }

        [Fact]
        public async Task ContactRequest_CustomFieldByDefinitionId_SerializesWithoutNulls()
        {
            var def = Guid.NewGuid();
            var h = new StubHandler().Enqueue("{\"data\":{}}", HttpStatusCode.Created);

            await new ContactService(Http(h)).CreateAsync(new ContactRequest
            {
                Name = "Ana",
                Number = "5511999999999",
                CustomFields = new[] { new ContactExtraField { DefinitionId = def, Value = "123" } },
                ExternalCodes = new[] { new ContactExtraField { Name = "erp", Value = "9" } },
            });

            h.Last.Body.Should().Contain($"\"customFields\":[{{\"value\":\"123\",\"definitionId\":\"{def}\"}}]")
                .And.Contain("\"externalCodes\":[{\"name\":\"erp\",\"value\":\"9\"}]")
                .And.NotContain("null");
        }

        // ---- Meta templates (batch + new fields) ----

        private const string Conn1 = "11111111-1111-4111-8111-111111111111";
        private const string Conn2 = "22222222-2222-4222-8222-222222222222";

        [Fact]
        public async Task MetaTemplates_CreateBatch_ParsesPartialResult()
        {
            var tpl = Guid.NewGuid();
            var json = "{\"success\":true,\"data\":{\"status\":\"partial\",\"total\":2,\"succeeded\":1,\"failed\":1,\"results\":["
                + $"{{\"connectionId\":\"{Conn1}\",\"wabaId\":\"w1\",\"status\":\"succeeded\",\"template\":{{\"id\":\"{tpl}\",\"name\":\"t\",\"connectionId\":\"{Conn1}\"}}}},"
                + $"{{\"connectionId\":\"{Conn2}\",\"status\":\"failed\",\"error\":{{\"code\":\"ERR_X\",\"message\":\"boom\",\"statusCode\":422}}}}]}}}}";
            var h = new StubHandler().Enqueue(json, (HttpStatusCode)207);
            var service = new MetaTemplateService(Http(h));

            var result = await service.CreateBatchAsync(
                new MetaTemplateCreateRequest { ConnectionIds = new[] { Conn1, Conn2 }, Name = "t", Category = "UTILITY", Language = "pt_BR", BodyText = "oi" },
                "idem-1");

            result.Status.Should().Be("partial");
            result.Failed.Should().Be(1);
            var items = result.Results.ToList();
            items[0].Template.Id.Should().Be(tpl);
            items[1].Error.Code.Should().Be("ERR_X");
            items[1].Error.StatusCode.Should().Be(422);
            h.Last.Body.Should().Contain("\"connectionIds\":[").And.NotContain("\"connectionId\":\"");
        }

        [Fact]
        public async Task MetaTemplates_CreateBatch_Validates()
        {
            var service = new MetaTemplateService(Http(new StubHandler()));

            Func<Task> none = () => service.CreateBatchAsync(new MetaTemplateCreateRequest());
            Func<Task> both = () => service.CreateBatchAsync(new MetaTemplateCreateRequest { ConnectionId = Conn1, ConnectionIds = new[] { Conn2 } });
            Func<Task> single = () => service.CreateAsync(new MetaTemplateCreateRequest { ConnectionIds = new[] { Conn1 } });

            await none.Should().ThrowAsync<ArgumentException>();
            await both.Should().ThrowAsync<ArgumentException>();
            await single.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task MetaTemplates_Get_ParsesMappingsAndQueues()
        {
            var json = "{\"data\":{\"id\":\"" + Guid.NewGuid() + "\",\"connectionId\":\"" + Conn1 + "\",\"name\":\"t\",\"components\":[],\"raw\":{},"
                + "\"variableMappings\":{\"1\":\"contact.name\"},\"fastResponseId\":null,\"queues\":[\"q1\"],\"queueUsers\":{\"q1\":null},"
                + "\"isActive\":true,\"templateGroupId\":\"g\",\"version\":2,\"versionLabel\":\"v2\",\"parentTemplateId\":null,"
                + "\"duplicatedFromTemplateId\":null,\"createdAt\":\"2026-01-01T00:00:00.000Z\",\"updatedAt\":\"2026-01-01T00:00:00.000Z\"}}";

            var t = await new MetaTemplateService(Http(new StubHandler().Enqueue(json))).GetAsync("x");

            t.Queues.Should().Equal("q1");
            t.QueueUsers.Should().ContainKey("q1");
            t.VariableMappings.Should().ContainKey("1");
            t.Version.Should().Be(2);
        }

        [Fact]
        public async Task MetaTemplates_List_SendsManagementAndTicketFilters()
        {
            var h = new StubHandler().Enqueue("{\"data\":[],\"pagination\":{\"total\":0,\"limit\":10,\"page\":1}}");

            await new MetaTemplateService(Http(h)).ListAsync(new MetaTemplateFilter { Management = true, TicketId = "t1" });

            h.Last.Path.Should().Contain("management=true").And.Contain("ticketId=t1");
        }
    }
}
