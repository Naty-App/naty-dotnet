using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class ChannelServiceV3 : V3ServiceBase, IChannelServiceV3
    {
        public ChannelServiceV3(IV3HttpClient client) : base(client) { }
        public ChannelServiceV3(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<ChannelInfoV3>> ListAsync(PaginationRequest pagination, CancellationToken cancellationToken = default)
        {
            var query = pagination?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<ChannelInfoV3>("api/v3/channels", query, cancellationToken);
        }

        public Task<ChannelInfoV3> GetAsync(Guid channelId, CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<ChannelInfoV3>($"api/v3/channels/{channelId}", null, cancellationToken);
        }
    }
}
