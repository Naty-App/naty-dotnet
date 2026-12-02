using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Enums;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services
{
    internal class MessageServiceFactory : IMessageService
    {
        private readonly IMessageService _messageService;

        public MessageServiceFactory(
              ApiVersion apiVersion,
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase> logger = null)
        {
            switch (apiVersion)
            {
                case ApiVersion.V1:
                    throw new Exception("This API version has been deprecated");
                case ApiVersion.V2:
                    _messageService = new V2.MessageService(client, settings, logger);
                    break;
                default:
                    _messageService = new V2.MessageService(client, settings, logger);
                    break;
            }
        }

        public async Task<IEnumerable<MessageResponse>> SendAsync(MessageRequest request, CancellationToken cancellationToken = default)
        {
            return await _messageService.SendAsync(request, cancellationToken);
        }

        public async Task<IEnumerable<MessageResponse>> SendAsync(MessageRequest request, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _messageService.SendAsync(request, options, cancellationToken);
        }

        public async Task<IEnumerable<MessagesResponse>> BulkSendAsync(IEnumerable<MessageRequest> request, CancellationToken cancellationToken = default)
        {
            return await _messageService.BulkSendAsync(request, cancellationToken);
        }

        public async Task<IEnumerable<MessagesResponse>> BulkSendAsync(IEnumerable<MessageRequest> request, IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _messageService.BulkSendAsync(request, options, cancellationToken);
        }
    }
}
