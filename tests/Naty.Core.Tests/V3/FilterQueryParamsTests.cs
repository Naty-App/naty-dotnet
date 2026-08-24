using FluentAssertions;
using Naty.Core.Models.V3;
using System.Collections.Generic;
using Xunit;

namespace Naty.Core.Tests.V3
{
    public class FilterQueryParamsTests
    {
        [Fact]
        public void PaginationRequest_WithPageAndLimit_ProducesCorrectDict()
        {
            // Arrange
            var filter = new PaginationRequest { Page = 2, Limit = 25 };

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result.Should().ContainKey("page").WhoseValue.Should().Be("2");
            result.Should().ContainKey("limit").WhoseValue.Should().Be("25");
        }

        [Fact]
        public void PaginationRequest_WithNullValues_ProducesEmptyDict()
        {
            // Arrange
            var filter = new PaginationRequest();

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public void ConnectionFilter_WithAllFields_ProducesCorrectDict()
        {
            // Arrange
            var filter = new ConnectionFilter
            {
                Status = ConnectionStatus.Connected,
                ChannelId = "channel-uuid",
                Provider = "naty",
                Page = 1,
                Limit = 10
            };

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result["status"].Should().Be("CONNECTED");
            result["channelId"].Should().Be("channel-uuid");
            result["provider"].Should().Be("naty");
            result["page"].Should().Be("1");
            result["limit"].Should().Be("10");
        }

        [Fact]
        public void TagFilter_WithPartialFields_OmitsNullFields()
        {
            // Arrange
            var filter = new TagFilter { Origin = TagOrigin.Ticket };

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result.Should().ContainKey("origin");
            result.Should().NotContainKey("search");
            result.Should().NotContainKey("orderBy");
        }

        [Fact]
        public void ContactFilter_WithIsVerifiedTrue_ConvertsToLowercase()
        {
            // Arrange
            var filter = new ContactFilter { IsVerified = true };

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result["isVerified"].Should().Be("true");
        }

        [Fact]
        public void TicketFilter_WithMultipleFields_ProducesCorrectDict()
        {
            // Arrange
            var filter = new TicketFilter
            {
                Status = TicketStatusV3.Open,
                CreatedAtFrom = "2026-01-01",
                OrderBy = "createdAt",
                OrderDir = "desc"
            };

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result["status"].Should().Be("OPEN");
            result["createdAtFrom"].Should().Be("2026-01-01");
            result["orderBy"].Should().Be("createdAt");
            result["orderDir"].Should().Be("desc");
        }

        [Fact]
        public void CampaignFilterV3_WithSentFrom_ProducesCorrectDict()
        {
            // Arrange
            var filter = new CampaignFilterV3 { SentFrom = "api", Status = CampaignStatus.Concluded };

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result["sentFrom"].Should().Be("api");
            result["status"].Should().Be("CONCLUDED");
        }

        [Fact]
        public void MetaTemplateFilter_WithFields_ProducesCorrectDict()
        {
            // Arrange
            var filter = new MetaTemplateFilter
            {
                ConnectionId = "connection-uuid",
                Status = "APPROVED",
                Category = "UTILITY",
                Language = "pt_BR",
                Search = "boas_vindas",
                Page = 1,
                Limit = 20
            };

            // Act
            var result = filter.ToQueryParams();

            // Assert
            result["connectionId"].Should().Be("connection-uuid");
            result["status"].Should().Be("APPROVED");
            result["category"].Should().Be("UTILITY");
            result["language"].Should().Be("pt_BR");
            result["search"].Should().Be("boas_vindas");
            result["page"].Should().Be("1");
            result["limit"].Should().Be("20");
        }
    }
}
