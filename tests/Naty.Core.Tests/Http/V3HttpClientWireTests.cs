using FluentAssertions;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using Naty.Core.V3;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    /// <summary>Verifies the wire format of the new V3 endpoints against a stub handler.</summary>
    public class V3HttpClientWireTests
    {
        private sealed class StubHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, string, HttpResponseMessage> _respond;
            public string Method, Path, Body, ContentType;

            public StubHandler(Func<HttpRequestMessage, string, HttpResponseMessage> respond) => _respond = respond;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                Method = request.Method.Method;
                Path = request.RequestUri.PathAndQuery;
                Body = request.Content == null ? null : await request.Content.ReadAsStringAsync();
                ContentType = request.Content?.Headers.ContentType?.MediaType;
                return _respond(request, Body);
            }
        }

        private static HttpResponseMessage Json(string json, HttpStatusCode code = HttpStatusCode.OK) =>
            new HttpResponseMessage(code) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        private static V3HttpClient Create(StubHandler h) =>
            new V3HttpClient(new HttpClient(h) { BaseAddress = new Uri("http://localhost/") });

        [Fact]
        public async Task CustomFieldGroups_ParsesUnwrappedArray()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler((r, b) => Json($"[{{\"id\":\"{id}\",\"name\":\"G\",\"order\":0,\"collapsedByDefault\":false,\"isActive\":true}}]"));
            var service = new ContactCustomFieldService(Create(h));

            var groups = await service.ListGroupsAsync(new CustomFieldGroupListOptions { IncludeDefinitions = true });

            h.Method.Should().Be("GET");
            h.Path.Should().Be("/api/v3/contacts/custom-field-groups?includeDefinitions=true");
            groups.Should().ContainSingle(g => g.Id == id && g.Name == "G");
        }

        [Fact]
        public async Task ReorderDefinitions_SendsPatchWithCamelCaseBody()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler((r, b) => Json("[]"));
            var service = new ContactCustomFieldService(Create(h));

            await service.ReorderDefinitionsAsync(new CustomFieldDefinitionReorderRequest { OrderedDefinitionIds = new[] { id } });

            h.Method.Should().Be("PATCH");
            h.Path.Should().Be("/api/v3/contacts/custom-field-definitions/reorder");
            h.Body.Should().Contain("\"orderedDefinitionIds\"").And.NotContain("OrderedDefinitionIds");
        }

        [Fact]
        public async Task DeleteGroup_Accepts200WithEmptyBody()
        {
            var h = new StubHandler((r, b) => new HttpResponseMessage(HttpStatusCode.OK));
            var service = new ContactCustomFieldService(Create(h));

            Func<Task> act = () => service.DeleteGroupAsync(Guid.NewGuid());

            await act.Should().NotThrowAsync();
            h.Method.Should().Be("DELETE");
        }

        [Fact]
        public async Task UploadAttachments_SendsMultipartWithAttachmentsField()
        {
            var contactId = Guid.NewGuid();
            var h = new StubHandler((r, b) => Json("{\"success\":true,\"data\":[{\"filename\":\"a.txt\",\"isAvailable\":true}]}", HttpStatusCode.Created));
            var service = new ContactService(Create(h));

            var result = await service.UploadAttachmentsAsync(contactId,
                new[] { new MediaUploadItem("a.txt", new MemoryStream(Encoding.UTF8.GetBytes("hi")), "text/plain") });

            h.Method.Should().Be("POST");
            h.Path.Should().Be($"/api/v3/contacts/{contactId}/attachments");
            h.ContentType.Should().Be("multipart/form-data");
            h.Body.Should().Contain("name=attachments").And.Contain("filename=a.txt");
            result.Should().ContainSingle(a => a.Filename == "a.txt");
        }

        [Fact]
        public async Task Contact_ParsesCustomFieldsWithMixedValueTypes()
        {
            var json = "{\"success\":true,\"data\":{\"id\":\"" + Guid.NewGuid() + "\",\"isBlocked\":true,\"customFields\":["
                     + "{\"id\":1,\"name\":\"Ativo\",\"value\":true,\"fieldType\":\"checkbox\"},"
                     + "{\"id\":2,\"name\":\"Tags\",\"value\":[\"a\",\"b\"],\"fieldType\":\"multi_select\"},"
                     + "{\"id\":3,\"name\":\"CPF\",\"value\":\"123\",\"fieldType\":\"text\"}]}}";
            var service = new ContactService(Create(new StubHandler((r, b) => Json(json))));

            var contact = await service.GetAsync(Guid.NewGuid());

            contact.IsBlocked.Should().BeTrue();
            var fields = new System.Collections.Generic.List<ContactCustomFieldValue>(contact.CustomFields);
            fields[0].Value.GetBoolean().Should().BeTrue();
            fields[1].Value.GetArrayLength().Should().Be(2);
            fields[2].Value.GetString().Should().Be("123");
        }

        [Fact]
        public async Task DeleteUser_Parses202Envelope()
        {
            var id = Guid.NewGuid();
            var h = new StubHandler((r, b) => Json($"{{\"success\":true,\"data\":{{\"id\":\"{id}\",\"deletionQueued\":true,\"openTicketsCount\":3}}}}", HttpStatusCode.Accepted));
            var service = new UserServiceV3(Create(h));

            var result = await service.DeleteAsync(id, new UserOpenTicketsOptions { OpenTicketsAction = "unassign" });

            h.Path.Should().Be($"/api/v3/users/{id}?openTicketsAction=unassign");
            result.DeletionQueued.Should().BeTrue();
            result.OpenTicketsCount.Should().Be(3);
        }

        [Fact]
        public async Task GetMessage_ParsesDetail()
        {
            var id = Guid.NewGuid();
            var json = $"{{\"success\":true,\"data\":{{\"id\":\"{id}\",\"messageId\":\"{id}\",\"body\":\"oi\",\"fromMe\":true,\"ackLabel\":\"read\",\"timestamp\":\"2026-01-01T10:00:00.000Z\",\"sender\":{{\"type\":\"user\",\"name\":\"Ana\",\"isContact\":false}}}}}}";
            var service = new MessageServiceV3(Create(new StubHandler((r, b) => Json(json))));

            var msg = await service.GetAsync(id);

            msg.Body.Should().Be("oi");
            msg.Sender.Type.Should().Be("user");
            msg.AckLabel.Should().Be("read");
        }
    }
}
