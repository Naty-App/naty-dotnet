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
    public class ChannelService : IChannelService
    {
        private readonly IChannelService _channelService;

        public ChannelService(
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
                    _channelService = new V2.ChannelService(client, settings, logger);
                    break;
                default:
                    _channelService = new V2.ChannelService(client, settings, logger);
                    break;
            }
        }

        public async Task<IEnumerable<ChannelResult>> ListAsync(CancellationToken cancellationToken = default)
        {
            return await _channelService.ListAsync(cancellationToken);
        }

        public async Task<IEnumerable<ChannelResult>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _channelService.ListAsync(options, cancellationToken);
        }
    }
}
