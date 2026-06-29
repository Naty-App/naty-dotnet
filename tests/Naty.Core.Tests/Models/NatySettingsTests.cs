using FluentAssertions;
using Naty.Core.Models;
using Xunit;

namespace Naty.Core.Tests.Models
{
    public class NatySettingsTests
    {
        [Fact]
        public void NatySettings_DefaultValues_ShouldBeSetCorrectly()
        {
            // Arrange & Act
            var settings = new NatySettings();

            // Assert
            settings.Retry.Should().Be(1);
            settings.MinMsgInterval.Should().Be(3000);
            settings.MaxMsgInterval.Should().Be(9000);
        }

        [Fact]
        public void NatySettings_CustomValues_ShouldBeSetCorrectly()
        {
            // Arrange & Act
            var settings = new NatySettings
            {
                BaseUrl = "https://api.example.com",
                JwtToken = "test-token",
                Retry = 3,
                MinMsgInterval = 5000,
                MaxMsgInterval = 15000
            };

            // Assert
            settings.BaseUrl.Should().Be("https://api.example.com");
            settings.JwtToken.Should().Be("test-token");
            settings.Retry.Should().Be(3);
            settings.MinMsgInterval.Should().Be(5000);
            settings.MaxMsgInterval.Should().Be(15000);
        }

        [Fact]
        public void NatySettings_ImplementsINatySettings()
        {
            // Arrange
            var settings = new NatySettings();

            // Act & Assert
            settings.Should().BeAssignableTo<INatySettings>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(5)]
        public void NatySettings_RetryProperty_AcceptsValidValues(int retryValue)
        {
            // Arrange & Act
            var settings = new NatySettings
            {
                Retry = retryValue
            };

            // Assert
            settings.Retry.Should().Be(retryValue);
        }

        [Theory]
        [InlineData(1000, 5000)]
        [InlineData(3000, 9000)]
        [InlineData(5000, 15000)]
        public void NatySettings_MessageIntervals_AcceptsValidValues(int min, int max)
        {
            // Arrange & Act
            var settings = new NatySettings
            {
                MinMsgInterval = min,
                MaxMsgInterval = max
            };

            // Assert
            settings.MinMsgInterval.Should().Be(min);
            settings.MaxMsgInterval.Should().Be(max);
        }
    }
}
