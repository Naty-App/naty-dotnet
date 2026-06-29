using FluentAssertions;
using Naty.Core.Exceptions;
using System;
using Xunit;

namespace Naty.Core.Tests.Exceptions
{
    public class MaxRequestPerHourExceptionTests
    {
        [Fact]
        public void Constructor_WithAllParameters_ShouldSetPropertiesCorrectly()
        {
            // Arrange
            var message = "Rate limit exceeded";
            var limit = 1000;
            var remaining = 0;
            var reset = DateTime.UtcNow.AddHours(1);

            // Act
            var exception = new MaxRequestPerHourException(message, limit, remaining, reset);

            // Assert
            exception.Message.Should().Be(message);
            exception.Limit.Should().Be(limit);
            exception.Remaining.Should().Be(remaining);
            exception.Reset.Should().Be(reset);
        }

        [Fact]
        public void MaxRequestPerHourException_ShouldInheritFromException()
        {
            // Arrange & Act
            var exception = new MaxRequestPerHourException("test", 100, 0, DateTime.UtcNow);

            // Assert
            exception.Should().BeAssignableTo<Exception>();
        }

        [Theory]
        [InlineData(100, 0)]
        [InlineData(1000, 50)]
        [InlineData(5000, 4999)]
        public void Constructor_WithDifferentLimits_ShouldStoreCorrectValues(int limit, int remaining)
        {
            // Arrange
            var reset = DateTime.UtcNow.AddMinutes(30);

            // Act
            var exception = new MaxRequestPerHourException("Rate limit", limit, remaining, reset);

            // Assert
            exception.Limit.Should().Be(limit);
            exception.Remaining.Should().Be(remaining);
        }
    }

    public class SlowDownExceptionTests
    {
        [Fact]
        public void Constructor_WithMessage_ShouldSetMessageCorrectly()
        {
            // Arrange
            var message = "Slow down request";

            // Act
            var exception = new SlowDownException(message);

            // Assert
            exception.Message.Should().Be(message);
        }

        [Fact]
        public void SlowDownException_ShouldInheritFromException()
        {
            // Arrange & Act
            var exception = new SlowDownException("test");

            // Assert
            exception.Should().BeAssignableTo<Exception>();
        }

        [Theory]
        [InlineData("Rate limit approaching")]
        [InlineData("Please slow down")]
        [InlineData("Too many requests")]
        public void Constructor_WithDifferentMessages_ShouldStoreCorrectly(string message)
        {
            // Arrange & Act
            var exception = new SlowDownException(message);

            // Assert
            exception.Message.Should().Be(message);
        }
    }

    public class NatyValidationExceptionTests
    {
        [Fact]
        public void Constructor_WithMessage_ShouldSetMessageCorrectly()
        {
            // Arrange
            var message = "Invalid configuration";

            // Act
            var exception = new NatyValidationException(message);

            // Assert
            exception.Message.Should().Be(message);
        }

        [Fact]
        public void NatyValidationException_ShouldInheritFromNatyHttpRequestException()
        {
            // Arrange & Act
            var exception = new NatyValidationException("test");

            // Assert
            exception.Should().BeAssignableTo<NatyHttpRequestException>();
        }

        [Theory]
        [InlineData("BaseUrl is required")]
        [InlineData("JwtToken cannot be null")]
        [InlineData("Invalid settings")]
        public void Constructor_WithDifferentMessages_ShouldStoreCorrectly(string message)
        {
            // Arrange & Act
            var exception = new NatyValidationException(message);

            // Assert
            exception.Message.Should().Be(message);
        }
    }

    public class NatyHttpRequestExceptionTests
    {
        [Fact]
        public void Constructor_WithMessage_ShouldSetMessageCorrectly()
        {
            // Arrange
            var message = "HTTP request failed";

            // Act
            var exception = new NatyHttpRequestException(message);

            // Assert
            exception.Message.Should().Be(message);
        }

        [Fact]
        public void NatyHttpRequestException_ShouldInheritFromHttpRequestException()
        {
            // Arrange & Act
            var exception = new NatyHttpRequestException("test");

            // Assert
            exception.Should().BeAssignableTo<System.Net.Http.HttpRequestException>();
        }
    }
}
