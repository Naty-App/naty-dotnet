using System.Threading;
using FluentAssertions;
using Moq;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.V3.Services
{
    public class MessageServiceV3Tests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly MessageServiceV3 _sut;

        public MessageServiceV3Tests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new MessageServiceV3(_mockClient.Object);
        }

        [Fact]
        public async Task SendAsync_PostsToCorrectPath()
        {
            // Arrange
            var ticketId = Guid.NewGuid();
            var request = new SendMessageRequestV3 { TicketId = ticketId, Body = "Hello!" };
            var expected = new MessageInfoV3 { Id = Guid.NewGuid(), Body = "Hello!" };
            _mockClient
                .Setup(c => c.PostAsync<SendMessageRequestV3, MessageInfoV3>("api/v3/messages", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.SendAsync(request);

            // Assert
            result.Body.Should().Be("Hello!");
            _mockClient.Verify(c => c.PostAsync<SendMessageRequestV3, MessageInfoV3>("api/v3/messages", request, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SendAsync_WithMediaKey_PostsCorrectRequest()
        {
            // Arrange
            var ticketId = Guid.NewGuid();
            var request = new SendMessageRequestV3
            {
                TicketId = ticketId,
                MediaKey = "file123.jpg",
                MediaType = MediaTypeV3.Image
            };
            var expected = new MessageInfoV3 { Id = Guid.NewGuid(), MediaUrl = "https://files/file123.jpg" };
            _mockClient
                .Setup(c => c.PostAsync<SendMessageRequestV3, MessageInfoV3>("api/v3/messages", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.SendAsync(request);

            // Assert
            result.MediaUrl.Should().EndWith("file123.jpg");
        }

        [Fact]
        public async Task SendAsync_WhenTicketClosed_ThrowsNatyApiV3Exception()
        {
            // Arrange
            var request = new SendMessageRequestV3 { TicketId = Guid.NewGuid(), Body = "test" };
            _mockClient
                .Setup(c => c.PostAsync<SendMessageRequestV3, MessageInfoV3>("api/v3/messages", request, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new NatyApiV3Exception(422, "req-id", "Ticket is closed"));

            // Act
            Func<Task> act = () => _sut.SendAsync(request);

            // Assert
            await act.Should().ThrowAsync<NatyApiV3Exception>()
                .Where(e => e.StatusCode == 422);
        }

        [Fact]
        public async Task SendAsync_WhenNetworkError_ThrowsNatyHttpRequestException()
        {
            // Arrange
            var request = new SendMessageRequestV3 { TicketId = Guid.NewGuid(), Body = "test" };
            _mockClient
                .Setup(c => c.PostAsync<SendMessageRequestV3, MessageInfoV3>("api/v3/messages", request, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new NatyHttpRequestException("Connection refused", new System.Net.Http.HttpRequestException("Connection refused")));

            // Act
            Func<Task> act = () => _sut.SendAsync(request);

            // Assert
            await act.Should().ThrowAsync<NatyHttpRequestException>();
        }
    }
}
