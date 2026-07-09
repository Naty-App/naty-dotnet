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
            ILogger<ServiceBase>? logger) : base(client, settings, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request)
        {
            return await CreateAsync(request, new CampaignRequestOptions
            {
                RetryAttempt = _settings.Retry,
                MinMsgInterval = _settings.MinMsgInterval,
                MaxMsgInterval = _settings.MaxMsgInterval,
            });
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateAsync(CampaignRequest request, CampaignRequestOptions options)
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
                var uploadResult = await ExecuteRequest(
                   _client.UploadMedias,
                   new List<UploadMediasRequest>
                   {
                        new UploadMediasRequest
                        {
                            FileContent = request.GlobalMedia.FileContent,
                            FileName = request.GlobalMedia.Filename,
                        }
                   },
                   options);

                createCampaignRequest.GlobalMediaKey = uploadResult.MediaKeys.First();
                createCampaignRequest.GlobalMediaType = request.GlobalMediaType;
            }

            foreach (var message in request.Messages)
            {
                switch (message)
                {
                    case AudioMessage audioMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(audioMessage, MediasType.Audio, options));
                        break;

                    case DocumentMessage documentMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(documentMessage, MediasType.Document, options));
                        break;

                    case ImageMessage imageMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(imageMessage, MediasType.Image, options));
                        break;

                    case TextMessage textMessage:
                        createCampaignRequest.AddMessage(CreateMessageRequest(textMessage));
                        break;

                    default:
                        throw new NotSupportedException($"Message type {message.GetType().Name} is not supported.");
                }
            }

            var result = await ExecuteRequest(_client.CreateCampaignAsync, createCampaignRequest, options);

            return new CampaignResponse
            {
                CampaignId = result.CampaignId,
                Name = result.Name,
                ScheduledMessages = result.ScheduledMessages,
            };
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaingId)
        {
            return await GetSummaryAsync(campaingId, DefaultRequestOptions);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CampaignSummaryResponse>> GetSummaryAsync(Guid campaingId, IRequestOptions options)
        {
            var result = await ExecuteRequest(_client.GetCampaignSummaryAsync,
            campaingId,
            options);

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
        public async Task<StartCampaignResponse> StartAsync(Guid campaignId)
        {
            return await StartAsync(campaignId, DefaultRequestOptions);
        }

        /// <inheritdoc/>
        public async Task<StartCampaignResponse> StartAsync(Guid campaignId, IRequestOptions options)
        {
            var result = await ExecuteRequest(_client.StartCampaignAsync,
                campaignId,
                options);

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
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaignId)
        {
            return await SuspendAsync(campaignId, DefaultRequestOptions);
        }

        /// <inheritdoc/>
        public async Task<SuspendCampaignResponse> SuspendAsync(Guid campaingId, IRequestOptions options)
        {
            var result = await ExecuteRequest(_client.SuspendCampaignAsync,
                    campaingId,
                    options);

            return new SuspendCampaignResponse
            {
                CampaignId = result.CampaignId,
                Name = result.Name,
                Message = result.Message,
            };
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request)
        {
            return await CreateInstantlyAsync(request, new CampaignRequestOptions
            {
                RetryAttempt = _settings.Retry,
                MinMsgInterval = _settings.MinMsgInterval,
                MaxMsgInterval = _settings.MaxMsgInterval,
            });
        }

        /// <inheritdoc/>
        public async Task<CampaignResponse> CreateInstantlyAsync(CampaignRequest request, CampaignRequestOptions options)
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
                var uploadResult = await ExecuteRequest(
                   _client.UploadMedias,
                   new List<UploadMediasRequest>
                   {
                        new UploadMediasRequest
                        {
                            FileContent = request.GlobalMedia.FileContent,
                            FileName = request.GlobalMedia.Filename,
                        }
                   },
                   options);

                createCampaignRequest.GlobalMediaKey = uploadResult.MediaKeys.First();
                createCampaignRequest.GlobalMediaType = request.GlobalMediaType;
            }

            foreach (var message in request.Messages)
            {
                switch (message)
                {
                    case AudioMessage audioMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(audioMessage, MediasType.Audio, options));
                        break;

                    case DocumentMessage documentMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(documentMessage, MediasType.Document, options));
                        break;

                    case ImageMessage imageMessage:
                        createCampaignRequest.AddMessage(await ProcessMediaMessageAsync(imageMessage, MediasType.Image, options));
                        break;

                    case TextMessage textMessage:
                        createCampaignRequest.AddMessage(CreateMessageRequest(textMessage));
                        break;

                    default:
                        throw new NotSupportedException($"Message type {message.GetType().Name} is not supported.");
                }
            }

            var result = await ExecuteRequest(_client.CreateCampaignInstantlyAsync, createCampaignRequest, options);

            return new CampaignResponse
            {
                CampaignId = result.CampaignId,
                Name = result.Name,
                ScheduledMessages = result.ScheduledMessages,
            };
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId)
        {
            return await DeleteAsync(campaignId, DefaultRequestOptions);
        }

        /// <inheritdoc/>
        public async Task<DeleteCampaignResponse> DeleteAsync(Guid campaignId, IRequestOptions options)
        {
            var result = await ExecuteRequest(_client.DeleteCampaignAsync,
                campaignId,
                options);

            return new DeleteCampaignResponse
            {
                CampaignId = result.CampaignId,
                Message = result.Message,
            };
        }
    }
}
