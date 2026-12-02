using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Naty.Core.Services.V2
{
    internal class ChannelService : ServiceBase, IChannelService
    {
        public ChannelService(
            INatyHttpClient client,
            INatySettings settings) : base(client, settings)
        {
        }

        public ChannelService(
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase> logger) : base(client, settings, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<ChannelResult>> ListAsync(CancellationToken cancellationToken = default)
        {
            return await ListAsync(DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<ChannelResult>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync(ct => _client.ListChannelAsync(ct), options, cancellationToken);

            return result.Select(x => new ChannelResult
            {
                Id = x.Id,
                Name = x.Name,
                Connections = x.Whatsapps.Select(y => new ChannelConnectionInfo
                {
                    Id = y.Id,
                    Name = y.Name,
                    Status = y.Status,
                }),
            });
        }
    }
}
