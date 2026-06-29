using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Naty.Core.Exceptions;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.V2.Requests.Commons;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Services
{
    public class ServiceBaseTests
    {
        private class TestServiceBase : ServiceBase
        {
            public TestServiceBase(INatyHttpClient client, INatySettings settings)
                : base(client, settings)
            {
            }

            public TestServiceBase(INatyHttpClient client, INatySettings settings, ILogger<ServiceBase>? logger)
                : base(client, settings, logger)
            {
            }

            public async Task<TResult> TestExecuteRequest<TParam, TResult>(
                Func<TParam, Task<Response<TResult>>> taskFunc,
                TParam parameter,
                IRequestOptions options)
                where TResult : class
            {
                return await ExecuteRequest(taskFunc, parameter, options);
            }

            public async Task<TResult> TestExecuteRequest<TResult>(
                Func<Task<Response<TResult>>> taskFunc,
                IRequestOptions options)
                where TResult : class
            {
                return await ExecuteRequest(taskFunc, options);
            }
        }

        [Fact]
        public void Constructor_WithValidSettings_ShouldNotThrow()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var settings = new NatySettings
            {
                BaseUrl = "https://api.test.com",
                JwtToken = "test-token"
            };

            // Act
            Action act = () => new TestServiceBase(mockClient.Object, settings);

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void Constructor_WithInvalidSettings_ShouldThrowArgumentException()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var settings = new NatySettings
            {
                BaseUrl = null,
                JwtToken = null
            };

            // Act
            Action act = () => new TestServiceBase(mockClient.Object, settings);

            // Assert
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Constructor_WithLogger_ShouldNotThrow()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var mockLogger = new Mock<ILogger<ServiceBase>>();
            var settings = new NatySettings
            {
                BaseUrl = "https://api.test.com",
                JwtToken = "test-token"
            };

            // Act
            Action act = () => new TestServiceBase(mockClient.Object, settings, mockLogger.Object);

            // Assert
            act.Should().NotThrow();
        }

        [Fact]
        public void DefaultRequestOptions_ShouldReturnOptionsWithSettingsValues()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var settings = new NatySettings
            {
                BaseUrl = "https://api.test.com",
                JwtToken = "test-token",
                Retry = 3,
                MinMsgInterval = 5000,
                MaxMsgInterval = 10000
            };
            var service = new TestServiceBase(mockClient.Object, settings);

            // Act
            var defaultOptions = service.GetType()
                .GetProperty("DefaultRequestOptions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.GetValue(service) as RequestOptions;

            // Assert
            defaultOptions.Should().NotBeNull();
            defaultOptions!.RetryAttempt.Should().Be(3);
            defaultOptions.MinMsgInterval.Should().Be(5000);
            defaultOptions.MaxMsgInterval.Should().Be(10000);
        }

        [Fact]
        public async Task ExecuteRequest_WithSuccessfulResponse_ShouldReturnData()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var settings = new NatySettings
            {
                BaseUrl = "https://api.test.com",
                JwtToken = "test-token"
            };
            var service = new TestServiceBase(mockClient.Object, settings);

            var expectedData = "test-data";
            var response = new Response<string>
            {
                Succeed = true,
                Data = expectedData
            };

            Func<Task<Response<string>>> taskFunc = () => Task.FromResult(response);
            var options = new RequestOptions { RetryAttempt = 0 };

            // Act
            var result = await service.TestExecuteRequest(taskFunc, options);

            // Assert
            result.Should().Be(expectedData);
        }

        [Fact]
        public async Task ExecuteRequest_WithMaxRequestPerHourError_ShouldThrowMaxRequestPerHourException()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var settings = new NatySettings
            {
                BaseUrl = "https://api.test.com",
                JwtToken = "test-token"
            };
            var service = new TestServiceBase(mockClient.Object, settings);

            var response = new Response<string>
            {
                Succeed = false,
                Error = ErrorCodes.ERR_MAX_REQUEST_PER_HOUR,
                Message = "Rate limit exceeded",
                Limiter = new RateLimiterInfo(1000, 0, DateTime.UtcNow.AddHours(1))
            };

            Func<Task<Response<string>>> taskFunc = () => Task.FromResult(response);
            var options = new RequestOptions { RetryAttempt = 0 };

            // Act
            Func<Task> act = async () => await service.TestExecuteRequest(taskFunc, options);

            // Assert
            await act.Should().ThrowAsync<MaxRequestPerHourException>()
                .WithMessage("Rate limit exceeded");
        }

        [Fact]
        public async Task ExecuteRequest_WithSlowDownErrorAndRetry_ShouldRetryAndSucceed()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var settings = new NatySettings
            {
                BaseUrl = "https://api.test.com",
                JwtToken = "test-token"
            };
            var service = new TestServiceBase(mockClient.Object, settings);

            var callCount = 0;
            var expectedData = "success-data";

            Func<Task<Response<string>>> taskFunc = () =>
            {
                callCount++;
                if (callCount == 1)
                {
                    return Task.FromResult(new Response<string>
                    {
                        Succeed = false,
                        Error = ErrorCodes.ERR_SLOW_DOWN,
                        Message = "Slow down"
                    });
                }
                return Task.FromResult(new Response<string>
                {
                    Succeed = true,
                    Data = expectedData
                });
            };

            var options = new RequestOptions { RetryAttempt = 1 };

            // Act
            var result = await service.TestExecuteRequest(taskFunc, options);

            // Assert
            result.Should().Be(expectedData);
            callCount.Should().Be(2);
        }

        [Fact]
        public async Task ExecuteRequest_WithGenericError_ShouldThrowException()
        {
            // Arrange
            var mockClient = new Mock<INatyHttpClient>();
            var settings = new NatySettings
            {
                BaseUrl = "https://api.test.com",
                JwtToken = "test-token"
            };
            var service = new TestServiceBase(mockClient.Object, settings);

            var response = new Response<string>
            {
                Succeed = false,
                Error = "ERR_UNKNOWN",
                Message = "Unknown error"
            };

            Func<Task<Response<string>>> taskFunc = () => Task.FromResult(response);
            var options = new RequestOptions { RetryAttempt = 0 };

            // Act
            Func<Task> act = async () => await service.TestExecuteRequest(taskFunc, options);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("ERR_UNKNOWN: Unknown error");
        }
    }
}
