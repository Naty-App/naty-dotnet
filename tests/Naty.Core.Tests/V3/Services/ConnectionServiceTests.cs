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
    public class ConnectionServiceTests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly ConnectionService _sut;

        public ConnectionServiceTests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new ConnectionService(_mockClient.Object);
        }

        [Fact]
        public async Task ListAsync_WithNullFilter_CallsCorrectPath()
        {
            // Arrange
            var expected = new PaginatedResult<ConnectionInfo>
            {
                Data = new[] { new ConnectionInfo { Id = Guid.NewGuid(), Name = "Test" } },
                Pagination = new PaginationInfo { Total = 1, Limit = 10, Page = 1 }
            };
            _mockClient
                .Setup(c => c.GetPagedAsync<ConnectionInfo>("api/v3/connections", It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.ListAsync(null);

            // Assert
            result.Should().Be(expected);
            _mockClient.Verify(c => c.GetPagedAsync<ConnectionInfo>(
                "api/v3/connections",
                It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ListAsync_WithFilter_PassesQueryParams()
        {
            // Arrange
            var filter = new ConnectionFilter { Status = ConnectionStatus.Connected, Page = 1, Limit = 20 };
            _mockClient
                .Setup(c => c.GetPagedAsync<ConnectionInfo>("api/v3/connections", It.Is<Dictionary<string, string>>(
                    d => d["status"] == "CONNECTED" && d["page"] == "1" && d["limit"] == "20"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PaginatedResult<ConnectionInfo> { Data = Array.Empty<ConnectionInfo>() });

            // Act
            var result = await _sut.ListAsync(filter);

            // Assert
            result.Should().NotBeNull();
            _mockClient.Verify(c => c.GetPagedAsync<ConnectionInfo>(
                "api/v3/connections",
                It.Is<Dictionary<string, string>>(d =>
                    d["status"] == "CONNECTED" && d["page"] == "1" && d["limit"] == "20"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAsync_CallsCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            var expected = new ConnectionInfo { Id = id, Name = "WhatsApp 1" };
            _mockClient
                .Setup(c => c.GetAsync<ConnectionInfo>($"api/v3/connections/{id}", null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.GetAsync(id);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public async Task RestartAsync_CallsCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient
                .Setup(c => c.PostAsync<object>($"api/v3/connections/{id}/restart", default(object), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.RestartAsync(id);

            // Assert
            _mockClient.Verify(c => c.PostAsync<object>($"api/v3/connections/{id}/restart", default(object), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAsync_WhenClientThrowsNatyApiV3Exception_PropagatesException()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient
                .Setup(c => c.GetAsync<ConnectionInfo>($"api/v3/connections/{id}", null, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new NatyApiV3Exception(404, "req-123", "Connection not found"));

            // Act
            Func<Task> act = () => _sut.GetAsync(id);

            // Assert
            await act.Should().ThrowAsync<NatyApiV3Exception>()
                .WithMessage("*404*");
        }

        [Fact]
        public async Task ListAsync_WhenClientThrowsNatyHttpRequestException_PropagatesException()
        {
            // Arrange
            _mockClient
                .Setup(c => c.GetPagedAsync<ConnectionInfo>(It.IsAny<string>(), It.IsAny<Dictionary<string, string>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new NatyHttpRequestException("Network error", new System.Net.Http.HttpRequestException("Network error")));

            // Act
            Func<Task> act = () => _sut.ListAsync(null);

            // Assert
            await act.Should().ThrowAsync<NatyHttpRequestException>();
        }
    }
}
