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
    internal sealed class QueueServiceFactory : IQueueService
    {
        private readonly IQueueService _queueService;

        public QueueServiceFactory(
            ApiVersion apiVersion,
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase>? logger = null)
        {
            switch (apiVersion)
            {
                case ApiVersion.V1:
                    throw new Exception("This API version has been deprecated");
                case ApiVersion.V2:
                    _queueService = new V2.QueueService(client, settings, logger);
                    break;
                default:
                    _queueService = new V2.QueueService(client, settings, logger);
                    break;
            }
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<QueueResponse>> ListAsync()
        {
            return await _queueService.ListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<QueueResponse>> ListAsync(IRequestOptions options)
        {
            return await _queueService.ListAsync(options);
        }
    }
}
