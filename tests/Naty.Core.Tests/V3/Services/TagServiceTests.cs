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
    public class TagServiceTests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly TagService _sut;

        public TagServiceTests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new TagService(_mockClient.Object);
        }

        [Fact]
        public async Task ListAsync_WithOriginFilter_PassesQueryParam()
        {
            // Arrange
            var filter = new TagFilter { Origin = TagOrigin.Ticket, Search = "vip" };
            _mockClient
                .Setup(c => c.GetPagedAsync<TagInfo>("api/v3/tags", It.Is<Dictionary<string, string>>(
                    d => d["origin"] == "ticket" && d["search"] == "vip"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PaginatedResult<TagInfo> { Data = Array.Empty<TagInfo>() });

            // Act
            var result = await _sut.ListAsync(filter);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateAsync_PostsToCorrectPath()
        {
            // Arrange
            var request = new TagRequest { Name = "VIP", Color = "#ff0000", Origin = TagOrigin.Contact };
            var expected = new TagInfo { Id = Guid.NewGuid(), Name = "VIP" };
            _mockClient
                .Setup(c => c.PostAsync<TagRequest, TagInfo>("api/v3/tags", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.CreateAsync(request);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public async Task UpdateAsync_PutsToCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            var request = new TagRequest { Name = "VIP Updated", Origin = TagOrigin.Contact };
            var expected = new TagInfo { Id = id, Name = "VIP Updated" };
            _mockClient
                .Setup(c => c.PutAsync<TagRequest, TagInfo>($"api/v3/tags/{id}", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.UpdateAsync(id, request);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public async Task DeleteAsync_CallsDeleteWithCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient
                .Setup(c => c.DeleteAsync($"api/v3/tags/{id}", It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.DeleteAsync(id);

            // Assert
            _mockClient.Verify(c => c.DeleteAsync($"api/v3/tags/{id}", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenApiFails_ThrowsNatyApiV3Exception()
        {
            // Arrange
            var request = new TagRequest { Name = "VIP", Origin = TagOrigin.Contact };
            _mockClient
                .Setup(c => c.PostAsync<TagRequest, TagInfo>("api/v3/tags", request, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new NatyApiV3Exception(422, "req-123", "Validation error"));

            // Act
            Func<Task> act = () => _sut.CreateAsync(request);

            // Assert
            await act.Should().ThrowAsync<NatyApiV3Exception>()
                .Where(e => e.StatusCode == 422);
        }
    }
}
