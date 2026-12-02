using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Consts;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Interfaces;
using Naty.Core.V2.Requests.CreateCampaign;
using Naty.Core.V2.Requests.UploadMedia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Naty.Core.Services.V2
{
    public sealed class CampaignService : ServiceBase, ICampaignService
    {
        public CampaignService(
            INatyHttpClient client,
            INatySettings settings) : base(client, settings)
        {
        }

        public CampaignService(
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase> logger) : base(client, settings, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request, CancellationToken cancellationToken = default)
        {
            return await CreateAsync(request, new CampaignRequestOptions
            {
                RetryAttempt = _settings.Retry,
                MinMsgInterval = _settings.MinMsgInterval,
                MaxMsgInterval = _settings.MaxMsgInterval,
            }, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request, CampaignRequestOptions options, CancellationToken cancellationToken = default)
        {
            var createCampaignRequest = new CreateCampaignRequest
            {
                WhatsappId = request.WhatsappId,
                ChannelId = request.ChannelId,
                CompanyCode = request.CompanyCode,
                Name = request.Name,
                QueueId = request.QueueId,
                UserId = request.UserId,
                GlobalBody = request.GlobalBody,
                TicketStatus = request.TicketStatus?.ToString().ToLower(),
                TemplateName = request.TemplateName,
                ScheduleStartDate = request.ScheduleStartDate,
                TimezoneOffset = request.TimezoneOffset,
                IsCampaignLogActive = request.IsCampaignLogActive,
            };

            if (request.GlobalMedia != null)
            {
                var uploadResult = await ExecuteRequestAsync((p, ct) => _client.UploadMedias(p, ct), new List<UploadMediasRequest>
                   {
                        new UploadMediasRequest
                        {
                            FileContent = request.GlobalMedia.FileContent,
                            FileName = request.GlobalMedia.Filename,
                        }
                   }, options, cancellationToken);

                createCampaignRequest.GlobalMediaKey = uploadResult.MediaKeys.First();
                createCampaignRequest.GlobalMediaType = request.GlobalMediaType;
            }

            foreach (var message in request.Messages)
            {
                switch (message)
                {
                    case AudioMessage audioMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(audioMessage, MediasType.Audio, options, cancellationToken));
                        break;

                    case DocumentMessage documentMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(documentMessage, MediasType.Document, options, cancellationToken));
                        break;

                    case ImageMessage imageMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(imageMessage, MediasType.Image, options, cancellationToken));
                        break;

                    case TextMessage textMessage:
                        createCampaignRequest.AddMessage(CreateMessageRequest(textMessage));
                        break;

                    default:
                        throw new NotSupportedException($"Message type {message.GetType().Name} is not supported.");
                }
            }

            var result = await ExecuteRequestAsync((p, ct) => _client.CreateCampaignAsync(p, ct), createCampaignRequest, options, cancellationToken);

            return new CampaignResponse
            {
                CampaignId = result.CampaignId,
                Name = result.Name,
                ScheduledMessages = result.ScheduledMessages,
            };
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await GetSummaryAsync(campaignId, DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync((p, ct) => _client.GetCampaignSummaryAsync(p, ct), campaignId, options, cancellationToken);

            return result.Select(x => new CampaignSummaryResponse
            {
                CampaignId = x.CampaignId,
                Name = x.Name,
                Summary = new CampaignSummaryInfo
                {
                    InvalidNumber = x.MessagesCount.InvalidNumber,
                    Pending = x.MessagesCount.Pending,
                    Read = x.MessagesCount.Read,
                    Received = x.MessagesCount.Received,
                    Scheduled = x.MessagesCount.Scheduled,
                    Sent = x.MessagesCount.Sent,
                },
            });
        }

        /// <inheritdoc/>
        public async Task<StartCampaignResponse> StartAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await StartAsync(campaignId, DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<StartCampaignResponse> StartAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync((p, ct) => _client.StartCampaignAsync(p, ct), campaignId, options, cancellationToken);

            return new StartCampaignResponse()
            {
                Message = result.Message,
                CampaignId = result.CampaignId,
                Name = result.Name,
                ProcessedMessages = result.ProcessedMessages,
                ScheduledMessages = result.ScheduledMessages,
                SentFrom = result.SentFrom,
                BatchDelay = new BatchDelay
                {
                    Maximum = result.MaxBatchDelay,
                    Minimum = result.MinBatchDelay,
                },
                IntervalBetweenMessages = new Interval
                {
                    Maximum = result.MaxMsgInterval,
                    Minimum = result.MinMsgInterval,
                }
            };
        }

        /// <inheritdoc/>
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await SuspendAsync(campaignId, DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync((p, ct) => _client.SuspendCampaignAsync(p, ct), campaignId, options, cancellationToken);

            return new SuspendCampaignResponse
            {
                CampaignId = result.CampaignId,
                Name = result.Name,
                Message = result.Message,
            };
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CancellationToken cancellationToken = default)
        {
            return await CreateInstantlyAsync(request, new CampaignRequestOptions
            {
                RetryAttempt = _settings.Retry,
                MinMsgInterval = _settings.MinMsgInterval,
                MaxMsgInterval = _settings.MaxMsgInterval,
            }, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CampaignRequestOptions options, CancellationToken cancellationToken = default)
        {
            var createCampaignRequest = new CreateCampaignRequest
            {
                WhatsappId = request.WhatsappId,
                ChannelId = request.ChannelId,
                CompanyCode = request.CompanyCode,
                Name = request.Name,
                QueueId = request.QueueId,
                UserId = request.UserId,
                GlobalBody = request.GlobalBody,
                TicketStatus = request.TicketStatus?.ToString().ToLower(),
                TemplateName = request.TemplateName,
                ScheduleStartDate = request.ScheduleStartDate,
                TimezoneOffset = request.TimezoneOffset,
                IsCampaignLogActive = request.IsCampaignLogActive,
            };

            if (request.GlobalMedia != null)
            {
                var uploadResult = await ExecuteRequestAsync((p, ct) => _client.UploadMedias(p, ct), new List<UploadMediasRequest>
                   {
                        new UploadMediasRequest
                        {
                            FileContent = request.GlobalMedia.FileContent,
                            FileName = request.GlobalMedia.Filename,
                        }
                   }, options, cancellationToken);

                createCampaignRequest.GlobalMediaKey = uploadResult.MediaKeys.First();
                createCampaignRequest.GlobalMediaType = request.GlobalMediaType;
            }

            foreach (var message in request.Messages)
            {
                switch (message)
                {
                    case AudioMessage audioMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(audioMessage, MediasType.Audio, options, cancellationToken));
                        break;

                    case DocumentMessage documentMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(documentMessage, MediasType.Document, options, cancellationToken));
                        break;

                    case ImageMessage imageMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(imageMessage, MediasType.Image, options, cancellationToken));
                        break;

                    case TextMessage textMessage:
                        createCampaignRequest.AddMessage(CreateMessageRequest(textMessage));
                        break;

                    default:
                        throw new NotSupportedException($"Message type {message.GetType().Name} is not supported.");
                }
            }

            var result = await ExecuteRequestAsync((p, ct) => _client.CreateCampaignInstantlyAsync(p, ct), createCampaignRequest, options, cancellationToken);

            return new CampaignResponse
            {
                CampaignId = result.CampaignId,
                Name = result.Name,
                ScheduledMessages = result.ScheduledMessages,
            };
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, CancellationToken cancellationToken = default)
        {
            return await DeleteAsync(campaignId, DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync((p, ct) => _client.DeleteCampaignAsync(p, ct), campaignId, options, cancellationToken);

            return new DeleteCampaignResponse
            {
                CampaignId = result.CampaignId,
                Message = result.Message,
            };
        }
    }
}
