using FluentAssertions;
using Naty.Core.Exceptions;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using Naty.Core.V3;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    /// <summary>
    /// Deserialization contracts: every payload below mirrors what the backend serializers
    /// (portal-naty-backend/src/helpers/api/v3/serializers) actually emit, including nulls.
    /// </summary>
    public class V3ApiContractTests
    {
        private const string Id1 = "11111111-1111-4111-8111-111111111111";
        private const string Id2 = "22222222-2222-4222-8222-222222222222";

        private static V3HttpClient Http(StubHandler h) =>
            new V3HttpClient(new HttpClient(h) { BaseAddress = new Uri("http://localhost/") });

        private static string Paged(string item) =>
            "{\"success\":true,\"requestId\":\"r\",\"data\":[" + item + "],\"pagination\":{\"total\":21,\"limit\":10,\"page\":2,\"totalPages\":3,\"hasNextPage\":true,\"hasPrevPage\":true}}";

        private static string One(string item) => "{\"success\":true,\"requestId\":\"r\",\"data\":" + item + "}";

        [Fact]
        public async Task Error_ParsesCodeMessageAndFieldDetails()
        {
            var h = new StubHandler().Enqueue(
                "{\"success\":false,\"requestId\":\"req-9\",\"error\":{\"code\":\"VALIDATION_ERROR\",\"message\":\"Invalid request\",\"details\":[{\"field\":\"number\",\"message\":\"INVALID_CONTACT_NUMBER\"}]}}",
                HttpStatusCode.BadRequest);

            Func<Task> act = () => new ContactService(Http(h)).CreateAsync(new ContactRequest { Name = "x", Number = "1" });

            var ex = (await act.Should().ThrowAsync<NatyApiV3Exception>()).Which;
            ex.StatusCode.Should().Be(400);
            ex.RequestId.Should().Be("req-9");
            ex.Code.Should().Be("VALIDATION_ERROR");
            ex.ApiMessage.Should().Be("Invalid request");
            ex.Details.Should().ContainSingle(d => d.Field == "number" && d.Message == "INVALID_CONTACT_NUMBER");
            ex.Message.Should().Contain("VALIDATION_ERROR").And.Contain("number: INVALID_CONTACT_NUMBER");
        }

        [Fact]
        public async Task Error_WithUnparseableBody_FallsBackToReasonPhrase()
        {
            var h = new StubHandler().Enqueue(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("<html>") });

            Func<Task> act = () => new UsageService(Http(h)).GetAsync();

            var ex = (await act.Should().ThrowAsync<NatyApiV3Exception>()).Which;
            ex.StatusCode.Should().Be(502);
            ex.Details.Should().BeEmpty();
        }

        [Fact]
        public async Task Pagination_ExposesAllFields()
        {
            var h = new StubHandler().Enqueue(Paged("{\"id\":\"" + Id1 + "\",\"name\":\"Q\"}"));

            var page = await new QueueServiceV3(Http(h)).ListAsync(new QueueFilter());

            page.Pagination.Should().BeEquivalentTo(new PaginationInfo
            {
                Total = 21, Limit = 10, Page = 2, TotalPages = 3, HasNextPage = true, HasPrevPage = true
            });
        }

        [Fact]
        public async Task Ticket_ParsesNestedObjectsAndDerivesIds()
        {
            var json = One("{\"id\":\"" + Id1 + "\",\"protocolNumber\":\"2026001\",\"subject\":null,\"status\":\"OPEN\",\"unreadMessages\":2,"
                + "\"lastMessage\":\"oi\",\"lastMessageType\":\"chat\",\"lastMessageTime\":\"2026-01-01T10:00:00.000Z\",\"isGroup\":false,"
                + "\"contact\":{\"id\":\"" + Id2 + "\",\"name\":\"Ana\",\"number\":\"5511\",\"profilePicUrl\":null},"
                + "\"queue\":{\"id\":\"" + Id1 + "\",\"name\":\"Vendas\"},\"user\":null,"
                + "\"channel\":{\"id\":\"" + Id2 + "\",\"name\":\"Canal\"},\"whatsapp\":{\"id\":\"" + Id1 + "\",\"name\":\"Zap\",\"status\":\"CONNECTED\"},"
                + "\"tags\":[{\"id\":\"" + Id1 + "\",\"name\":\"vip\",\"color\":null}],\"createdAt\":\"2026-01-01T09:00:00.000Z\",\"updatedAt\":\"2026-01-01T09:30:00.000Z\"}");

            var t = await new TicketService(Http(new StubHandler().Enqueue(json))).GetAsync(Guid.Parse(Id1));

            t.ProtocolNumber.Should().Be("2026001");
            t.UnreadMessages.Should().Be(2);
            t.Contact.Name.Should().Be("Ana");
            t.ContactId.Should().Be(Guid.Parse(Id2));
            t.QueueId.Should().Be(Guid.Parse(Id1));
            t.UserId.Should().BeNull();
            t.ChannelId.Should().Be(Guid.Parse(Id2));
            t.WhatsappId.Should().Be(Guid.Parse(Id1));
            t.Whatsapp.Status.Should().Be("CONNECTED");
            t.Tags.Should().ContainSingle(x => x.Name == "vip");
        }

        [Fact]
        public void Ticket_ExplicitIdsStillWork()
        {
            var contact = Guid.NewGuid();
            new TicketInfo { ContactId = contact }.ContactId.Should().Be(contact);
        }

        [Fact]
        public async Task Channel_ParsesConnectionsField()
        {
            var json = One("{\"id\":\"" + Id1 + "\",\"name\":\"Canal\",\"connections\":[{\"id\":\"" + Id2 + "\",\"name\":\"Zap\",\"status\":null}],\"createdAt\":\"2026-01-01T00:00:00.000Z\"}");

            var ch = await new ChannelServiceV3(Http(new StubHandler().Enqueue(json))).GetAsync(Guid.Parse(Id1));

            ch.Connections.Should().ContainSingle(c => c.Name == "Zap");
#pragma warning disable CS0618
            ch.Whatsapps.Should().BeSameAs(ch.Connections);
#pragma warning restore CS0618
        }

        [Fact]
        public async Task Queue_AcceptsNullPositionAndParsesInactivity()
        {
            var json = One("{\"id\":\"" + Id1 + "\",\"name\":\"Q\",\"position\":null,\"color\":null,\"greetingMessage\":null,\"inactiveMessage\":\"bye\","
                + "\"inactiveMessageDelay\":30,\"inactiveMessageEnabled\":true,\"users\":[{\"id\":\"" + Id2 + "\",\"name\":\"U\",\"email\":\"u@x.com\"}],\"createdAt\":\"2026-01-01T00:00:00.000Z\"}");

            var q = await new QueueServiceV3(Http(new StubHandler().Enqueue(json))).GetAsync(Guid.Parse(Id1));

            q.Position.Should().BeNull();
            q.InactiveMessageEnabled.Should().BeTrue();
            q.InactiveMessageDelay.Should().Be(30);
            q.Users.Should().ContainSingle();
        }

        [Fact]
        public async Task Connection_ParsesStringBattery()
        {
            var json = One("{\"id\":\"" + Id1 + "\",\"name\":\"Zap\",\"number\":\"5511\",\"status\":\"CONNECTED\",\"provider\":\"naty\",\"isDefault\":true,"
                + "\"channelId\":null,\"companyCode\":null,\"battery\":\"85\",\"plugged\":true,\"createdAt\":\"2026-01-01T00:00:00.000Z\"}");

            var c = await new ConnectionService(Http(new StubHandler().Enqueue(json))).GetAsync(Guid.Parse(Id1));

            c.Battery.Should().Be("85");
            c.Plugged.Should().BeTrue();
        }

        [Fact]
        public async Task User_ParsesActiveFlagPhoneAndNullQueuePosition()
        {
            var json = One("{\"id\":\"" + Id1 + "\",\"name\":\"Ana\",\"email\":\"a@x.com\",\"phoneNumber\":null,\"profile\":\"admin\",\"status\":\"online\","
                + "\"isActive\":true,\"lastSeen\":null,\"queues\":[{\"id\":\"" + Id2 + "\",\"name\":\"Q\",\"position\":null}]}");

            var u = await new UserServiceV3(Http(new StubHandler().Enqueue(json))).GetAsync(Guid.Parse(Id1));

            u.IsActive.Should().BeTrue();
            u.Queues.Single().Position.Should().BeNull();
        }

        [Fact]
        public async Task Usage_ParsesNestedAndKeepsFlatAccessors()
        {
            var json = One("{\"messages\":{\"used\":40,\"limit\":100,\"remaining\":60,\"resetAt\":\"2026-02-01T00:00:00.000Z\"},"
                + "\"subscription\":{\"status\":\"active\",\"expiresAt\":null}}");

            var u = await new UsageService(Http(new StubHandler().Enqueue(json))).GetAsync();

            u.Messages.Remaining.Should().Be(60);
            u.Used.Should().Be(40);
            u.Limit.Should().Be(100);
            u.ResetAt.Should().Be(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));
            u.SubscriptionStatus.Should().Be("active");
            u.SubscriptionExpiresAt.Should().BeNull();
        }

        [Fact]
        public async Task Media_AcceptsNullSizeAndThumbnail()
        {
            var json = One("{\"mediaKey\":\"k\",\"mediaType\":null,\"mediaName\":\"a.png\",\"mediaUrl\":null,\"size\":null,\"mimeType\":null,\"thumbnailUrl\":\"http://t\"}");

            var m = await new MediaService(Http(new StubHandler().Enqueue(json))).GetAsync("k");

            m.Size.Should().BeNull();
            m.ThumbnailUrl.Should().Be("http://t");
        }

        [Fact]
        public async Task Webhook_ParsesMaskedSecret()
        {
            var json = One("{\"id\":\"" + Id1 + "\",\"endpoint\":\"https://x\",\"triggers\":[\"ticket.created\"],\"isActive\":true,\"secret\":\"***\","
                + "\"createdAt\":\"2026-01-01T00:00:00.000Z\",\"updatedAt\":\"2026-01-02T00:00:00.000Z\"}");

            var w = await new WebhookService(Http(new StubHandler().Enqueue(json))).GetAsync(Guid.Parse(Id1));

            w.Secret.Should().Be("***");
            w.Triggers.Should().Equal("ticket.created");
        }

        [Fact]
        public async Task CampaignList_ParsesFlatScheduleFieldsAndRefs()
        {
            var json = Paged("{\"id\":\"" + Id1 + "\",\"name\":\"Promo\",\"status\":\"ACTIVE\",\"connectionMode\":\"fixed\",\"boardId\":null,\"laneId\":null,"
                + "\"sentFrom\":\"api\",\"scheduledMessages\":10,\"processedMessages\":3,\"connectionType\":\"naty\",\"templateName\":null,"
                + "\"minBatchDelay\":null,\"maxBatchDelay\":5,\"minMsgInterval\":3,\"maxMsgInterval\":9,\"startTime\":\"08:00\",\"endTime\":null,"
                + "\"scheduleStartDate\":null,\"recurrence\":null,\"whatsapp\":{\"id\":\"" + Id2 + "\",\"name\":\"Zap\"},\"channel\":null,\"queue\":null,"
                + "\"createdAt\":\"2026-01-01T00:00:00.000Z\",\"updatedAt\":\"2026-01-01T00:00:00.000Z\"}");

            var page = await new CampaignServiceV3(Http(new StubHandler().Enqueue(json))).ListAsync(new CampaignFilterV3());

            var c = page.Data.Single();
            c.SentFrom.Should().Be("api");
            c.MaxBatchDelay.Should().Be(5);
            c.StartTime.Should().Be("08:00");
            c.Whatsapp.Name.Should().Be("Zap");
            c.Channel.Should().BeNull();
        }

        [Fact]
        public async Task CampaignDetail_ParsesTemplateTimingAndMetrics()
        {
            var json = One("{\"id\":\"" + Id1 + "\",\"name\":\"Promo\",\"status\":\"SCHEDULED\",\"connectionMode\":\"fixed\",\"sentFrom\":\"api\",\"connectionType\":\"official\","
                + "\"scheduledMessages\":2,\"processedMessages\":0,"
                + "\"template\":{\"name\":\"boas_vindas\",\"language\":\"pt_BR\",\"header\":{\"type\":\"TEXT\",\"text\":\"Oi\"},\"variableMappings\":null},"
                + "\"metrics\":{\"scheduled\":2,\"pending\":2,\"sent\":0,\"received\":0,\"read\":0,\"invalidNumber\":0,\"failedToSend\":0},"
                + "\"timing\":{\"startTime\":null,\"endTime\":null,\"minBatchDelay\":null,\"maxBatchDelay\":null,\"minMsgInterval\":null,\"maxMsgInterval\":null,"
                + "\"scheduleStartDate\":\"2026-03-01T10:00:00.000Z\",\"recurrence\":{\"frequency\":\"daily\"}},"
                + "\"whatsapp\":null,\"channel\":null,\"queue\":null,\"createdAt\":\"2026-01-01T00:00:00.000Z\",\"updatedAt\":null}");

            var c = await new CampaignServiceV3(Http(new StubHandler().Enqueue(json))).GetAsync(Guid.Parse(Id1));

            c.Template.Name.Should().Be("boas_vindas");
            c.Template.Header.GetProperty("type").GetString().Should().Be("TEXT");
            c.Metrics.Pending.Should().Be(2);
            c.Timing.Recurrence.GetProperty("frequency").GetString().Should().Be("daily");
        }

        [Fact]
        public async Task CampaignRequest_SerializesRecurrenceAndTemplateBodyParameters()
        {
            var h = new StubHandler().Enqueue(One("{\"id\":\"" + Id1 + "\"}"), HttpStatusCode.Created);
            var request = new CampaignRequestV3
            {
                Name = "n",
                Recurrence = new CampaignRecurrence
                {
                    Frequency = CampaignRecurrenceFrequency.Custom,
                    Interval = 2,
                    IntervalUnit = CampaignRecurrenceIntervalUnit.Week,
                    Weekdays = new[] { 1, 3 },
                    EndAfterOccurrences = 5,
                },
                Messages = new[]
                {
                    new CampaignMessageItem
                    {
                        Contact = new CampaignContactItem { Number = "5511999999999" },
                        Template = new CampaignMessageTemplate
                        {
                            BodyParameters = new[] { new CampaignTemplateBodyParameter { ParameterName = "nome", Text = "Ana" } },
                            Header = new CampaignTemplateHeader { Type = "DOCUMENT", MediaKey = "k", FileName = "a.pdf" },
                        },
                    },
                },
            };

            await new CampaignServiceV3(Http(h)).CreateAsync(request);

            h.Last.Body.Should().Contain("\"recurrence\":{\"frequency\":\"custom\",\"interval\":2,\"intervalUnit\":\"week\",\"weekdays\":[1,3],\"endAfterOccurrences\":5}")
                .And.Contain("\"bodyParameters\":[{\"parameterName\":\"nome\",\"text\":\"Ana\"}]")
                .And.Contain("\"fileName\":\"a.pdf\"")
                .And.NotContain("null");
        }

        [Fact]
        public async Task ContactFilter_SendsIsArchived()
        {
            var h = new StubHandler().Enqueue(Paged("{\"id\":\"" + Id1 + "\",\"name\":\"x\"}"));

            await new ContactService(Http(h)).ListAsync(new ContactFilter { IsArchived = true });

            h.Last.Path.Should().Contain("isArchived=true");
        }
    }
}
