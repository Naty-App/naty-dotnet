using Microsoft.Extensions.Logging;
using Naty.Core.Consts;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Interfaces;
using Naty.Core.V2.Requests.SendMessage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Naty.Core.Services.V2
{
    internal class MessageService : ServiceBase, IMessageService
    {
        public MessageService(
            INatyHttpClient client,
            INatySettings settings) : base(client, settings)
        {
        }

        public MessageService(
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase> logger) : base(client, settings, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<MessageResponse>> SendAsync(MessageRequest request, CancellationToken cancellationToken = default)
        {
            return await SendAsync(request, DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<MessageResponse>> SendAsync(MessageRequest request, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var sendMessageRequest = new SendMessageRequest
            {
                WhatsappId = request.WhatsappId,
                ChannelId = request.ChannelId,
            };

            foreach (var message in request.Messages)
            {
                switch (message)
                {
                    case AudioMessage audioMessage:
                        sendMessageRequest.AddMessage(await ProcessMediaMessageAsync(audioMessage, MediasType.Audio, options, cancellationToken));
                        break;

                    case DocumentMessage documentMessage:
                        sendMessageRequest.AddMessage(await ProcessMediaMessageAsync(documentMessage, MediasType.Document, options, cancellationToken));
                        break;

                    case ImageMessage imageMessage:
                        sendMessageRequest.AddMessage(await ProcessMediaMessageAsync(imageMessage, MediasType.Image, options, cancellationToken));
                        break;

                    case TextMessage textMessage:
                        sendMessageRequest.AddMessage(CreateMessageRequest(textMessage));
                        break;

                    default:
                        throw new NotSupportedException($"Message type {message.GetType().Name} is not supported.");
                }
            }

            var result = await ExecuteRequestAsync((p, ct) => _client.SendMessageAsync(p, ct), sendMessageRequest, options, cancellationToken);

            return result.Select(x => new MessageResponse
            {
                IntegrationId = x.IntegrationId,
                MessageId = x.MessageId,
            });
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<MessagesResponse>> BulkSendAsync(IEnumerable<MessageRequest> request, CancellationToken cancellationToken = default)
        {
            return await BulkSendAsync(request, DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<MessagesResponse>> BulkSendAsync(IEnumerable<MessageRequest> request, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = new List<MessagesResponse>();

            foreach (var message in request)
            {
                await SendAsync(message, options, cancellationToken);
                Thread.Sleep(1000);
            }

            return result;
        }
    }

}
