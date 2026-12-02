using System.Threading;
using FluentAssertions;
using Moq;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.V3.Services
{
    public class ContactExtrasTests
    {
        private readonly Mock<IV3HttpClient> _client = new Mock<IV3HttpClient>();
        private readonly ContactService _sut;

        public ContactExtrasTests() => _sut = new ContactService(_client.Object);

        [Theory]
        [InlineData("block")]
        [InlineData("unblock")]
        [InlineData("archive")]
        [InlineData("unarchive")]
        public async Task StateChanges_PostToCorrectPath(string action)
        {
            var id = Guid.NewGuid();
            var path = $"api/v3/contacts/{id}/{action}";
            _client.Setup(c => c.PostAsync<It.IsAnyType, ContactInfoV3>(path, It.IsAny<It.IsAnyType>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new ContactInfoV3 { Id = id });

            var result = action switch
            {
                "block" => await _sut.BlockAsync(id),
                "unblock" => await _sut.UnblockAsync(id),
                "archive" => await _sut.ArchiveAsync(id),
                _ => await _sut.UnarchiveAsync(id),
            };

            result.Id.Should().Be(id);
        }

        [Fact]
        public async Task BlockAsync_WithBlockedUntil_PassesRequest()
        {
            var id = Guid.NewGuid();
            var until = DateTimeOffset.UtcNow.AddDays(1);
            _client.Setup(c => c.PostAsync<ContactBlockRequest, ContactInfoV3>(
                        $"api/v3/contacts/{id}/block", It.Is<ContactBlockRequest>(r => r.BlockedUntil == until), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new ContactInfoV3 { Id = id, IsBlocked = true });

            var result = await _sut.BlockAsync(id, new ContactBlockRequest { BlockedUntil = until });

            result.IsBlocked.Should().BeTrue();
        }

        [Fact]
        public async Task ListAttachmentsAsync_CallsCorrectPath()
        {
            var id = Guid.NewGuid();
            _client.Setup(c => c.GetAsync<List<ContactAttachmentInfo>>($"api/v3/contacts/{id}/attachments", null, It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<ContactAttachmentInfo> { new ContactAttachmentInfo { Filename = "a.pdf" } });

            var result = await _sut.ListAttachmentsAsync(id);

            result.Should().ContainSingle(a => a.Filename == "a.pdf");
        }

        [Fact]
        public async Task UploadAttachmentsAsync_UsesAttachmentsFieldName()
        {
            var id = Guid.NewGuid();
            var items = new[] { new MediaUploadItem("a.pdf", new MemoryStream(), "application/pdf") };
            _client.Setup(c => c.UploadAsync<List<ContactAttachmentInfo>>(
                        $"api/v3/contacts/{id}/attachments", "attachments", items, It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<ContactAttachmentInfo>());

            await _sut.UploadAttachmentsAsync(id, items);

            _client.VerifyAll();
        }

        [Fact]
        public async Task UploadAttachmentsAsync_NullItems_Throws()
        {
            Func<Task> act = () => _sut.UploadAttachmentsAsync(Guid.NewGuid(), null);
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task DeleteAttachmentAsync_CallsCorrectPath()
        {
            var c = Guid.NewGuid();
            var a = Guid.NewGuid();
            _client.Setup(x => x.DeleteAsync($"api/v3/contacts/{c}/attachments/{a}", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            await _sut.DeleteAttachmentAsync(c, a);

            _client.Verify(x => x.DeleteAsync($"api/v3/contacts/{c}/attachments/{a}", It.IsAny<CancellationToken>()), Times.Once);
        }
    }

    public class ContactCustomFieldServiceTests
    {
        private const string Groups = "api/v3/contacts/custom-field-groups";
        private const string Defs = "api/v3/contacts/custom-field-definitions";
        private readonly Mock<IV3HttpClient> _client = new Mock<IV3HttpClient>();
        private readonly ContactCustomFieldService _sut;

        public ContactCustomFieldServiceTests() => _sut = new ContactCustomFieldService(_client.Object);

        [Fact]
        public async Task ListGroupsAsync_SendsFlagsAsQuery()
        {
            _client.Setup(c => c.GetRawAsync<List<CustomFieldGroupInfo>>(Groups,
                        It.Is<Dictionary<string, string>>(d => d["includeInactive"] == "true" && d["includeDefinitions"] == "true"), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<CustomFieldGroupInfo>());

            await _sut.ListGroupsAsync(new CustomFieldGroupListOptions { IncludeInactive = true, IncludeDefinitions = true });

            _client.VerifyAll();
        }

        [Fact]
        public async Task ListGroupsAsync_NoOptions_SendsEmptyQuery()
        {
            _client.Setup(c => c.GetRawAsync<List<CustomFieldGroupInfo>>(Groups, It.Is<Dictionary<string, string>>(d => d.Count == 0), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<CustomFieldGroupInfo>());

            await _sut.ListGroupsAsync();

            _client.VerifyAll();
        }

        [Fact]
        public async Task GroupCrud_UsesRawVerbsAndPaths()
        {
            var id = Guid.NewGuid();
            var req = new CustomFieldGroupRequest { Name = "G" };
            _client.Setup(c => c.PostRawAsync<CustomFieldGroupRequest, CustomFieldGroupInfo>(Groups, req, It.IsAny<CancellationToken>())).ReturnsAsync(new CustomFieldGroupInfo());
            _client.Setup(c => c.PutRawAsync<CustomFieldGroupRequest, CustomFieldGroupInfo>($"{Groups}/{id}", req, It.IsAny<CancellationToken>())).ReturnsAsync(new CustomFieldGroupInfo());
            _client.Setup(c => c.DeleteAsync($"{Groups}/{id}", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            await _sut.CreateGroupAsync(req);
            await _sut.UpdateGroupAsync(id, req);
            await _sut.DeleteGroupAsync(id);

            _client.VerifyAll();
        }

        [Fact]
        public async Task ReorderGroupsAsync_SendsOrderedIds()
        {
            var ids = new[] { Guid.NewGuid(), Guid.NewGuid() };
            _client.Setup(c => c.PatchRawAsync<CustomFieldGroupReorderRequest, List<CustomFieldGroupInfo>>(
                        $"{Groups}/reorder", It.Is<CustomFieldGroupReorderRequest>(r => r.OrderedGroupIds.SequenceEqual(ids)), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<CustomFieldGroupInfo>());

            await _sut.ReorderGroupsAsync(ids);

            _client.VerifyAll();
        }

        [Fact]
        public async Task DefinitionCrudAndReorder_UseRawVerbsAndPaths()
        {
            var id = Guid.NewGuid();
            var req = new CustomFieldDefinitionRequest { Name = "CPF", FieldType = CustomFieldTypes.Text };
            var reorder = new CustomFieldDefinitionReorderRequest { OrderedDefinitionIds = new[] { id } };
            _client.Setup(c => c.GetRawAsync<List<CustomFieldDefinitionInfo>>(Defs, It.Is<Dictionary<string, string>>(d => d["includeInactive"] == "true"), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<CustomFieldDefinitionInfo>());
            _client.Setup(c => c.PostRawAsync<CustomFieldDefinitionRequest, CustomFieldDefinitionInfo>(Defs, req, It.IsAny<CancellationToken>())).ReturnsAsync(new CustomFieldDefinitionInfo());
            _client.Setup(c => c.PutRawAsync<CustomFieldDefinitionRequest, CustomFieldDefinitionInfo>($"{Defs}/{id}", req, It.IsAny<CancellationToken>())).ReturnsAsync(new CustomFieldDefinitionInfo());
            _client.Setup(c => c.PatchRawAsync<CustomFieldDefinitionReorderRequest, List<CustomFieldDefinitionInfo>>($"{Defs}/reorder", reorder, It.IsAny<CancellationToken>())).ReturnsAsync(new List<CustomFieldDefinitionInfo>());
            _client.Setup(c => c.DeleteAsync($"{Defs}/{id}", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            await _sut.ListDefinitionsAsync(true);
            await _sut.CreateDefinitionAsync(req);
            await _sut.UpdateDefinitionAsync(id, req);
            await _sut.ReorderDefinitionsAsync(reorder);
            await _sut.DeleteDefinitionAsync(id);

            _client.VerifyAll();
        }
    }

    public class UserServiceV3ActionsTests
    {
        private readonly Mock<IV3HttpClient> _client = new Mock<IV3HttpClient>();
        private readonly UserServiceV3 _sut;

        public UserServiceV3ActionsTests() => _sut = new UserServiceV3(_client.Object);

        [Fact]
        public async Task ActivateAsync_PatchesActivate()
        {
            var id = Guid.NewGuid();
            _client.Setup(c => c.PatchAsync<object, UserInfoV3>($"api/v3/users/{id}/activate", It.IsAny<object>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new UserInfoV3 { Id = id });

            (await _sut.ActivateAsync(id)).Id.Should().Be(id);
        }

        [Fact]
        public async Task DeactivateAsync_SendsOptionsInBody()
        {
            var id = Guid.NewGuid();
            var target = Guid.NewGuid();
            _client.Setup(c => c.PatchAsync<UserOpenTicketsOptions, UserInfoV3>($"api/v3/users/{id}/deactivate",
                        It.Is<UserOpenTicketsOptions>(o => o.OpenTicketsAction == "transfer" && o.TargetUserId == target), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new UserInfoV3 { Id = id });

            await _sut.DeactivateAsync(id, new UserOpenTicketsOptions { OpenTicketsAction = OpenTicketsActions.Transfer, TargetUserId = target });

            _client.VerifyAll();
        }

        [Fact]
        public async Task DeleteAsync_WithoutOptions_NoQueryString()
        {
            var id = Guid.NewGuid();
            _client.Setup(c => c.DeleteAsync<UserDeletionResult>($"api/v3/users/{id}", It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new UserDeletionResult { Id = id, DeletionQueued = true });

            (await _sut.DeleteAsync(id)).DeletionQueued.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteAsync_WithOptions_AppendsQueryString()
        {
            var id = Guid.NewGuid();
            var target = Guid.NewGuid();
            _client.Setup(c => c.DeleteAsync<UserDeletionResult>($"api/v3/users/{id}?openTicketsAction=transfer&targetUserId={target}", It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new UserDeletionResult { Id = id });

            await _sut.DeleteAsync(id, new UserOpenTicketsOptions { OpenTicketsAction = "transfer", TargetUserId = target });

            _client.VerifyAll();
        }

        [Fact]
        public async Task MessageGetAsync_CallsCorrectPath()
        {
            var id = Guid.NewGuid();
            var messages = new Mock<IV3HttpClient>();
            messages.Setup(c => c.GetAsync<MessageDetailV3>($"api/v3/messages/{id}", null, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new MessageDetailV3 { Id = id });

            var result = await new MessageServiceV3(messages.Object).GetAsync(id);

            result.Id.Should().Be(id);
        }
    }
}
