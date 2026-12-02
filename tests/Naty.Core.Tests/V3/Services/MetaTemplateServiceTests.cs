using System.Threading;
using FluentAssertions;
using Moq;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.V3.Services
{
    public class MetaTemplateServiceTests
    {
        private readonly Mock<IV3HttpClient> _mockClient;
        private readonly MetaTemplateService _sut;

        public MetaTemplateServiceTests()
        {
            _mockClient = new Mock<IV3HttpClient>();
            _sut = new MetaTemplateService(_mockClient.Object);
        }

        [Fact]
        public async Task ListAsync_CallsCorrectPathAndPreservesSync()
        {
            // Arrange
            var filter = new MetaTemplateFilter { Status = "APPROVED", Page = 2, Limit = 10 };
            var sync = new MetaTemplateListSyncSummary
            {
                Status = "synchronized",
                AttemptedAt = DateTime.UtcNow,
                Connections = Array.Empty<MetaTemplateConnectionSyncResult>()
            };
            _mockClient
                .Setup(c => c.GetEnvelopeAsync<MetaTemplateListEnvelope>(
                    "api/v3/meta/templates",
                    It.Is<Dictionary<string, string>>(d => d["status"] == "APPROVED" && d["page"] == "2"), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new MetaTemplateListEnvelope
                {
                    Data = new[] { new MetaTemplateInfo { Name = "boas_vindas" } },
                    Pagination = new PaginationInfo { Total = 1, Page = 2, Limit = 10 },
                    Sync = sync
                });

            // Act
            var result = await _sut.ListAsync(filter);

            // Assert
            result.Data.Single().Name.Should().Be("boas_vindas");
            result.Pagination.Page.Should().Be(2);
            result.Sync.Should().Be(sync);
        }

        [Fact]
        public async Task GetAsync_CallsCorrectPath()
        {
            // Arrange
            var expected = new MetaTemplateInfo { Id = Guid.NewGuid(), Name = "pedido_confirmado" };
            _mockClient
                .Setup(c => c.GetAsync<MetaTemplateInfo>("api/v3/meta/templates/meta-template-1", null, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.GetAsync("meta-template-1");

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public async Task CreateAsync_PostsToCorrectPath()
        {
            // Arrange
            var request = new MetaTemplateCreateRequest
            {
                ConnectionId = Guid.NewGuid().ToString(),
                Name = "boas_vindas",
                Category = "UTILITY",
                Language = "pt_BR",
                BodyText = "Ola {{1}}"
            };
            var expected = new MetaTemplateInfo { Id = Guid.NewGuid(), Name = request.Name };
            _mockClient
                .Setup(c => c.PostAsync<MetaTemplateCreateRequest, MetaTemplateInfo>("api/v3/meta/templates", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.CreateAsync(request);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public async Task CreateAsync_WithIdempotencyKey_AddsHeader()
        {
            // Arrange
            var request = new MetaTemplateCreateRequest { Name = "boas_vindas" };
            var key = Guid.NewGuid().ToString();
            _mockClient
                .Setup(c => c.PostAsync<MetaTemplateCreateRequest, MetaTemplateInfo>(
                    "api/v3/meta/templates",
                    request,
                    It.Is<Dictionary<string, string>>(h => h["Idempotency-Key"] == key), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new MetaTemplateInfo { Name = request.Name });

            // Act
            var result = await _sut.CreateAsync(request, key);

            // Assert
            result.Name.Should().Be("boas_vindas");
        }

        [Fact]
        public async Task UpdateAsync_PatchesCorrectPath()
        {
            // Arrange
            var request = new MetaTemplateUpdateRequest { BodyText = "Novo corpo" };
            var expected = new MetaTemplateInfo { Id = Guid.NewGuid(), Name = "template_editado" };
            _mockClient
                .Setup(c => c.PatchAsync<MetaTemplateUpdateRequest, MetaTemplateInfo>("api/v3/meta/templates/template-id", request, It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.UpdateAsync("template-id", request);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsDeletePayload()
        {
            // Arrange
            var expected = new MetaTemplateDeleteResult
            {
                Id = Guid.NewGuid(),
                MetaTemplateId = "meta-template-1",
                Deleted = true
            };
            _mockClient
                .Setup(c => c.DeleteAsync<MetaTemplateDeleteResult>("api/v3/meta/templates/meta-template-1", It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            // Act
            var result = await _sut.DeleteAsync("meta-template-1");

            // Assert
            result.Deleted.Should().BeTrue();
            result.MetaTemplateId.Should().Be("meta-template-1");
        }
    }
}
