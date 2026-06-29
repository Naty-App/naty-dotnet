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
    public class CampaignServiceV3Tests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly CampaignServiceV3 _sut;

        public CampaignServiceV3Tests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new CampaignServiceV3(_mockClient.Object);
        }

        [Fact]
        public async Task ListAsync_WithStatusFilter_PassesCorrectQueryParam()
        {
            // Arrange
            var filter = new CampaignFilterV3 { Status = CampaignStatus.Active };
            _mockClient
                .Setup(c => c.GetPagedAsync<CampaignInfoV3>("api/v3/campaigns", It.Is<Dictionary<string, string>>(
                    d => d["status"] == "ACTIVE")))
                .ReturnsAsync(new PaginatedResult<CampaignInfoV3> { Data = Array.Empty<CampaignInfoV3>() });

            // Act
            var result = await _sut.ListAsync(filter);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task CreateAsync_PostsToCorrectPath()
        {
            // Arrange
            var request = new CampaignRequestV3 { Name = "Promo Junho" };
            var expected = new CampaignInfoV3 { Id = Guid.NewGuid(), Name = "Promo Junho" };
            _mockClient
                .Setup(c => c.PostAsync<CampaignRequestV3, CampaignInfoV3>("api/v3/campaigns", request))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.CreateAsync(request);

            // Assert
            result.Name.Should().Be("Promo Junho");
        }

        [Fact]
        public async Task CreateInstantAsync_PostsToInstantPath()
        {
            // Arrange
            var request = new CampaignRequestV3 { Name = "Flash Sale" };
            var expected = new CampaignInfoV3 { Id = Guid.NewGuid(), Name = "Flash Sale" };
            _mockClient
                .Setup(c => c.PostAsync<CampaignRequestV3, CampaignInfoV3>("api/v3/campaigns/instant", request))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.CreateInstantAsync(request);

            // Assert
            _mockClient.Verify(c => c.PostAsync<CampaignRequestV3, CampaignInfoV3>("api/v3/campaigns/instant", request), Times.Once);
        }

        [Fact]
        public async Task SuspendAsync_PatchesCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient
                .Setup(c => c.PatchAsync<object>($"api/v3/campaigns/{id}/suspend", default(object)))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.SuspendAsync(id);

            // Assert
            _mockClient.Verify(c => c.PatchAsync<object>($"api/v3/campaigns/{id}/suspend", default(object)), Times.Once);
        }

        [Fact]
        public async Task ResumeAsync_PatchesCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient
                .Setup(c => c.PatchAsync<object>($"api/v3/campaigns/{id}/resume", default(object)))
                .Returns(Task.CompletedTask);

            // Act
            await _sut.ResumeAsync(id);

            // Assert
            _mockClient.Verify(c => c.PatchAsync<object>($"api/v3/campaigns/{id}/resume", default(object)), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_CallsDeleteWithCorrectPath()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockClient.Setup(c => c.DeleteAsync($"api/v3/campaigns/{id}")).Returns(Task.CompletedTask);

            // Act
            await _sut.DeleteAsync(id);

            // Assert
            _mockClient.Verify(c => c.DeleteAsync($"api/v3/campaigns/{id}"), Times.Once);
        }
    }
}
