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
    public class WebhookServiceTests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly WebhookService _sut;

        public WebhookServiceTests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new WebhookService(_mockClient.Object);
        }

        [Fact]
        public async Task ListAsync_CallsCorrectPath()
        {
            // Arrange
            _mockClient
                .Setup(c => c.GetPagedAsync<WebhookInfo>("api/v3/webhooks", It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PaginatedResult<WebhookInfo> { Data = Array.Empty<WebhookInfo>() });

            // Act
            var result = await _sut.ListAsync(null);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateAsync_PostsToCorrectPath()
        {
            // Arrange
            var request = new WebhookRequest
            {
                Endpoint = "https://example.com/webhook",
                Triggers = new[] { WebhookTrigger.TicketCreated, WebhookTrigger.MessageReceived }
            };
            var expected = new WebhookInfo { Id = Guid.NewGuid(), Endpoint = request.Endpoint };
            _mockClient
                .Setup(c => c.PostAsync<WebhookRequest, WebhookInfo>("api/v3/webhooks", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.CreateAsync(request);

            // Assert
            result.Endpoint.Should().Be("https://example.com/webhook");
        }

        [Fact]
        public async Task UpdateAsync_PutsToCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            var request = new WebhookUpdateRequest { IsActive = false };
            var expected = new WebhookInfo { Id = id, IsActive = false };
            _mockClient
                .Setup(c => c.PutAsync<WebhookUpdateRequest, WebhookInfo>($"api/v3/webhooks/{id}", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.UpdateAsync(id, request);

            // Assert
            result.IsActive.Should().BeFalse();
        }

        [Fact]
        public async Task TestAsync_PostsToTestPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient
                .Setup(c => c.PostAsync<object>($"api/v3/webhooks/{id}/test", default(object), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.TestAsync(id);

            // Assert
            _mockClient.Verify(c => c.PostAsync<object>($"api/v3/webhooks/{id}/test", default(object), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_CallsDeleteWithCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient.Setup(c => c.DeleteAsync($"api/v3/webhooks/{id}", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            // Act
            await _sut.DeleteAsync(id);

            // Assert
            _mockClient.Verify(c => c.DeleteAsync($"api/v3/webhooks/{id}", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenApiFails_ThrowsNatyApiV3Exception()
        {
            // Arrange
            var request = new WebhookRequest { Endpoint = "not-a-url", Triggers = Array.Empty<string>() };
            _mockClient
                .Setup(c => c.PostAsync<WebhookRequest, WebhookInfo>("api/v3/webhooks", request, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new NatyApiV3Exception(400, "req-id", "Invalid endpoint URL"));

            // Act
            Func<Task> act = () => _sut.CreateAsync(request);

            // Assert
            await act.Should().ThrowAsync<NatyApiV3Exception>()
                .Where(e => e.StatusCode == 400);
        }
    }
}
