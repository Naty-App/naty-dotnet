using FluentAssertions;
using Naty.Core.Extensions;
using Naty.Core.Models;
using System;
using Xunit;

namespace Naty.Core.Tests.Extensions
{
    public class NatySettingsExtensionTests
    {
        [Fact]
        public void EnsureValidSettings_WithValidSettings_ShouldNotThrow()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = "https://api.naty.chat",
                JwtToken = "valid-token-123"
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void EnsureValidSettings_WithNullBaseUrl_ShouldThrowArgumentException()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = null,
                JwtToken = "valid-token-123"
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void EnsureValidSettings_WithEmptyBaseUrl_ShouldThrowArgumentException()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = "",
                JwtToken = "valid-token-123"
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void EnsureValidSettings_WithInvalidBaseUrl_ShouldThrowArgumentException()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = "not-a-valid-url",
                JwtToken = "valid-token-123"
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void EnsureValidSettings_WithNullJwtToken_ShouldThrowArgumentNullException()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = "https://api.naty.chat",
                JwtToken = null
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().Throw<ArgumentNullException>()
                .WithParameterName("JwtToken");
        }

        [Fact]
        public void EnsureValidSettings_WithEmptyJwtToken_ShouldThrowArgumentNullException()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = "https://api.naty.chat",
                JwtToken = ""
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void EnsureValidSettings_WithWhitespaceJwtToken_ShouldThrowArgumentNullException()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = "https://api.naty.chat",
                JwtToken = "   "
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void EnsureValidSettings_WithInvalidMessageIntervals_ShouldThrowArgumentException()
        {
            // Arrange
            var settings = new NatySettings
            {
                BaseUrl = "https://api.naty.chat",
                JwtToken = "valid-token",
                MinMsgInterval = 10000,
                MaxMsgInterval = 5000  // Min > Max
            };

            // Act
            Action act = () => settings.EnsureValidSettings();

            // Assert
            act.Should().Throw<ArgumentException>();
        }
    }
}
