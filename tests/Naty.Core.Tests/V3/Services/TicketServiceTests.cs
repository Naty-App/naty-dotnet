using System.Threading;
using FluentAssertions;
using Moq;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.V3.Services
{
    public class TicketServiceTests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly TicketService _sut;

        public TicketServiceTests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new TicketService(_mockClient.Object);
        }

        [Fact]
        public async Task ListAsync_WithStatusFilter_PassesCorrectQueryParam()
        {
            // Arrange
            var filter = new TicketFilter { Status = TicketStatusV3.Open };
            _mockClient
                .Setup(c => c.GetPagedAsync<TicketInfo>("api/v3/tickets", It.Is<Dictionary<string, string>>(
                    d => d["status"] == "OPEN"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PaginatedResult<TicketInfo> { Data = Array.Empty<TicketInfo>() });

            // Act
            var result = await _sut.ListAsync(filter);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAsync_CallsCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            var expected = new TicketInfo { Id = id, Status = TicketStatusV3.Open };
            _mockClient
                .Setup(c => c.GetAsync<TicketInfo>($"api/v3/tickets/{id}", null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.GetAsync(id);

            // Assert
            result.Id.Should().Be(id);
        }

        [Fact]
        public async Task CreateAsync_PostsToCorrectPath()
        {
            // Arrange
            var contactId = Guid.NewGuid();
            var request = new TicketRequest { ContactId = contactId, Status = TicketStatusV3.Open };
            var expected = new TicketInfo { Id = Guid.NewGuid(), ContactId = contactId };
            _mockClient
                .Setup(c => c.PostAsync<TicketRequest, TicketInfo>("api/v3/tickets", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.CreateAsync(request);

            // Assert
            result.ContactId.Should().Be(contactId);
        }

        [Fact]
        public async Task PatchAsync_PatchesToCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            var request = new TicketPatchRequest { Status = TicketStatusV3.Closed };
            var expected = new TicketInfo { Id = id, Status = TicketStatusV3.Closed };
            _mockClient
                .Setup(c => c.PatchAsync<TicketPatchRequest, TicketInfo>($"api/v3/tickets/{id}", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.PatchAsync(id, request);

            // Assert
            result.Status.Should().Be(TicketStatusV3.Closed);
        }

        [Fact]
        public async Task ListMessagesAsync_CallsCorrectPath()
        {
            // Arrange
            var ticketId = Guid.NewGuid();
            var filter = new TicketMessagesFilter { OrderDir = "desc", Limit = 50 };
            _mockClient
                .Setup(c => c.GetPagedAsync<MessageInfoV3>(
                    $"api/v3/tickets/{ticketId}/messages",
                    It.Is<Dictionary<string, string>>(d => d["orderDir"] == "desc" && d["limit"] == "50"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PaginatedResult<MessageInfoV3> { Data = Array.Empty<MessageInfoV3>() });

            // Act
            var result = await _sut.ListMessagesAsync(ticketId, filter);

            // Assert
            result.Should().NotBeNull();
            _mockClient.Verify(c => c.GetPagedAsync<MessageInfoV3>(
                $"api/v3/tickets/{ticketId}/messages",
                It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAsync_WhenNotFound_ThrowsNatyApiV3Exception()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient
                .Setup(c => c.GetAsync<TicketInfo>($"api/v3/tickets/{id}", null, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new NatyApiV3Exception(404, "req-id", "Ticket not found"));

            // Act
            Func<Task> act = () => _sut.GetAsync(id);

            // Assert
            await act.Should().ThrowAsync<NatyApiV3Exception>()
                .Where(e => e.StatusCode == 404);
        }
    }
}
