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
    internal sealed class WhatsappServiceFactory : IWhatsappService
    {
        private readonly IWhatsappService _whatsappService;
        public WhatsappServiceFactory(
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
                    _whatsappService = new V2.WhatsappService(client, settings, logger);
                    break;
                default:
                    _whatsappService = new V2.WhatsappService(client, settings, logger);
                    break;
            }
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<WhatsappResponse>> ListAsync()
        {
            return await _whatsappService.ListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<WhatsappResponse>> ListAsync(IRequestOptions options)
        {
            return await _whatsappService.ListAsync(options);
        }

        /// <inheritdoc/>
        public async Task<StartWhatsappResponse> StartConnectionAsync(Guid whatsappId)
        {
            return await _whatsappService.StartConnectionAsync(whatsappId);
        }

        /// <inheritdoc/>
        public async Task<StartWhatsappResponse> StartConnectionAsync(Guid whatsappId, IRequestOptions options)
        {
            return await _whatsappService.StartConnectionAsync(whatsappId, options);
        }
    }
}
