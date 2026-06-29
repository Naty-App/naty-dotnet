using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class QueueServiceV3 : V3ServiceBase, IQueueServiceV3
    {
        public QueueServiceV3(IV3HttpClient client) : base(client) { }
        public QueueServiceV3(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<QueueInfoV3>> ListAsync(QueueFilter filter)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<QueueInfoV3>("api/v3/queues", query);
        }

        public Task<QueueInfoV3> GetAsync(Guid queueId)
        {
            return _client.GetAsync<QueueInfoV3>($"api/v3/queues/{queueId}", null);
        }
    }
}
