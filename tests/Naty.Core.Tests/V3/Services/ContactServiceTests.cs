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
    public class ContactServiceTests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly ContactService _sut;

        public ContactServiceTests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new ContactService(_mockClient.Object);
        }

        [Fact]
        public async Task ListAsync_WithSearchFilter_PassesQueryParam()
        {
            // Arrange
            var filter = new ContactFilter { Search = "João", Page = 1, Limit = 10 };
            _mockClient
                .Setup(c => c.GetPagedAsync<ContactInfoV3>("api/v3/contacts", It.Is<Dictionary<string, string>>(
                    d => d["search"] == "João"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PaginatedResult<ContactInfoV3> { Data = Array.Empty<ContactInfoV3>() });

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
            var expected = new ContactInfoV3 { Id = id, Name = "João Silva" };
            _mockClient
                .Setup(c => c.GetAsync<ContactInfoV3>($"api/v3/contacts/{id}", null, It.IsAny<CancellationToken>()))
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
            var request = new ContactRequest { Name = "Maria", Number = "5511999999999" };
            var expected = new ContactInfoV3 { Id = Guid.NewGuid(), Name = "Maria" };
            _mockClient
                .Setup(c => c.PostAsync<ContactRequest, ContactInfoV3>("api/v3/contacts", request, It.IsAny<CancellationToken>()))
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
            var request = new ContactRequest { Name = "Maria Updated" };
            var expected = new ContactInfoV3 { Id = id, Name = "Maria Updated" };
            _mockClient
                .Setup(c => c.PutAsync<ContactRequest, ContactInfoV3>($"api/v3/contacts/{id}", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.UpdateAsync(id, request);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public async Task PatchAsync_PatchesToCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            var request = new ContactRequest { TreatmentName = "Mari" };
            var expected = new ContactInfoV3 { Id = id, TreatmentName = "Mari" };
            _mockClient
                .Setup(c => c.PatchAsync<ContactRequest, ContactInfoV3>($"api/v3/contacts/{id}", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.PatchAsync(id, request);

            // Assert
            result.TreatmentName.Should().Be("Mari");
        }

        [Fact]
        public async Task DeleteAsync_CallsDeleteWithCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient.Setup(c => c.DeleteAsync($"api/v3/contacts/{id}", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            // Act
            await _sut.DeleteAsync(id);

            // Assert
            _mockClient.Verify(c => c.DeleteAsync($"api/v3/contacts/{id}", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenRateLimited_ThrowsMaxRequestPerHourException()
        {
            // Arrange
            var request = new ContactRequest { Name = "Test", Number = "5511000000000" };
            _mockClient
                .Setup(c => c.PostAsync<ContactRequest, ContactInfoV3>("api/v3/contacts", request, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new MaxRequestPerHourException("Rate limit exceeded", 100, 0, DateTime.UtcNow.AddHours(1)));

            // Act
            Func<Task> act = () => _sut.CreateAsync(request);

            // Assert
            await act.Should().ThrowAsync<MaxRequestPerHourException>();
        }
    }
}
