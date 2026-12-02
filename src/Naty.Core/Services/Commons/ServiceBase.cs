using Microsoft.Extensions.Logging;
using Naty.Core.Exceptions;
using Naty.Core.Extensions;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.V2.Requests.Commons;
using Naty.Core.V2.Requests.UploadMedia;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Naty.Core.Services.Commons
{
    public class ServiceBase
    {
        protected readonly INatyHttpClient _client;
        protected readonly INatySettings _settings;
        protected readonly ILogger<ServiceBase> _logger;

        public ServiceBase(INatyHttpClient client, INatySettings settings)
            : this(client, settings, null)
        {
        }

        public ServiceBase(INatyHttpClient client, INatySettings settings, ILogger<ServiceBase> logger)
        {
            settings.EnsureValidSettings();
            _settings = settings;
            _client = client;
            _logger = logger;
        }

        protected RequestOptions DefaultRequestOptions
        {
            get => new RequestOptions
            {
                RetryAttempt = _settings.Retry,
                MinMsgInterval = _settings.MinMsgInterval,
                MaxMsgInterval = _settings.MaxMsgInterval,
            };
        }

        protected async Task<TResult> ExecuteRequestAsync<TParam, TResult>(
            Func<TParam, CancellationToken, Task<Response<TResult>>> taskFunc,
            TParam parameter,
            IRequestOptions options,
            CancellationToken cancellationToken = default)
            where TResult : class
        {
            int attempt = 0;
            while (true)
            {
                try
                {
                    var response = await taskFunc(parameter, cancellationToken);
                    if (response.Succeed)
                    {
                        return response.Data;
                    }

                    switch (response.Error)
                    {
                        case ErrorCodes.ERR_MAX_REQUEST_PER_HOUR:
                            throw new MaxRequestPerHourException(
                                response.Message,
                                response.Limiter.Limit,
                                response.Limiter.Remaining,
                                response.Limiter.Reset);

                        case ErrorCodes.ERR_SLOW_DOWN:
                            throw new SlowDownException(response.Message);
                        default:
                            throw new Exception($"{response.Error}: {response.Message}");
                    }

                }
                catch (SlowDownException sdEx) when (attempt < options.RetryAttempt)
                {
                    int retryDelay = 15000;
                    attempt++;
                    _logger?.LogWarning("Retry attempt {Attempt} failed: {Message}. Retrying in {DelayMs}ms...", attempt, sdEx.Message, retryDelay);
                    await Task.Delay(retryDelay, cancellationToken);
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        protected async Task<TResult> ExecuteRequestAsync<TResult>(
            Func<CancellationToken, Task<Response<TResult>>> taskFunc,
            IRequestOptions options,
            CancellationToken cancellationToken = default)
            where TResult : class
        {
            int attempt = 0;
            while (true)
            {
                try
                {
                    var response = await taskFunc(cancellationToken);

                    // If we have data, return it regardless of the Succeed flag
                    // This handles cases where the API returns data but marks Succeed as false
                    if (response.Data != null)
                    {
                        return response.Data;
                    }

                    if (response.Succeed)
                    {
                        return response.Data;
                    }

                    // Handle known error codes
                    switch (response.Error)
                    {
                        case ErrorCodes.ERR_MAX_REQUEST_PER_HOUR:
                            throw new MaxRequestPerHourException(
                                response.Message,
                                response.Limiter.Limit,
                                response.Limiter.Remaining,
                                response.Limiter.Reset);

                        case ErrorCodes.ERR_SLOW_DOWN:
                            throw new SlowDownException(response.Message);

                        default:
                            // If error is empty or null, use a generic message
                            var errorMessage = string.IsNullOrWhiteSpace(response.Error)
                                ? $"API request failed: {response.Message ?? "Unknown error"}"
                                : $"{response.Error}: {response.Message}";
                            throw new Exception(errorMessage);
                    }

                }
                catch (SlowDownException sdEx) when (attempt < options.RetryAttempt)
                {
                    int retryDelay = 15000;
                    attempt++;
                    _logger?.LogWarning("Retry attempt {Attempt} failed: {Message}. Retrying in {DelayMs}ms...", attempt, sdEx.Message, retryDelay);
                    await Task.Delay(retryDelay, cancellationToken);
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        protected Task<TResult> ExecuteRequest<TParam, TResult>(
            Func<TParam, Task<Response<TResult>>> taskFunc,
            TParam parameter,
            IRequestOptions options)
            where TResult : class
        {
            return ExecuteRequestAsync<TParam, TResult>((p, _) => taskFunc(p), parameter, options);
        }

        protected Task<TResult> ExecuteRequest<TResult>(
            Func<Task<Response<TResult>>> taskFunc,
            IRequestOptions options)
            where TResult : class
        {
            return ExecuteRequestAsync<TResult>(_ => taskFunc(), options);
        }

        protected async Task<MessageItem> ProcessMediaMessageAsync(
            dynamic mediaMessage,
            string mediaType,
            IRequestOptions options,
            CancellationToken cancellationToken = default)
        {
            var uploadResult = await ExecuteRequestAsync(
                (p, ct) => _client.UploadMedias(p, ct),
                new List<UploadMediasRequest>
                {
            new UploadMediasRequest
            {
                FileContent = mediaMessage.Media.FileContent,
                FileName = mediaMessage.Media.Filename,
            }
                },
                options,
                cancellationToken);

            var messageRequest = CreateMessageRequest(mediaMessage);
            messageRequest.MediaKey = uploadResult.MediaKeys.First();
            messageRequest.MediaType = mediaType;
            return messageRequest;
        }

        protected MessageItem CreateMessageRequest(dynamic message)
        {
            return new MessageItem
            {
                Number = message.Number,
                Body = message is TextMessage || message is DocumentMessage ? message.Message : null,
                Name = message.ContactInfo?.Name,
                Email = message.ContactInfo?.Email,
                TreatmentName = message.ContactInfo?.TreatmentName,
                CustomFieldRequests = message.ContactInfo?.CustomFieldRequests != null
                    ? ((IDictionary<string, string>)message.ContactInfo.CustomFieldRequests)
                        .Select(x => new CustomFieldRequest
                        {
                            Name = x.Key,
                            Value = x.Value
                        })
                    : null,
                Tags = message.ContactInfo?.Tags,
                IntegrationId = message.IntegrationId,
            };
        }
    }
}
