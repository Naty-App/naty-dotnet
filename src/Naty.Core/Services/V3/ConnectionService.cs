using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class ConnectionService : V3ServiceBase, IConnectionService
    {
        public ConnectionService(IV3HttpClient client) : base(client) { }
        public ConnectionService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<ConnectionInfo>> ListAsync(ConnectionFilter filter, CancellationToken cancellationToken = default)
        {
            var query = filter?.ToQueryParams() ?? new System.Collections.Generic.Dictionary<string, string>();
            return _client.GetPagedAsync<ConnectionInfo>("api/v3/connections", query, cancellationToken);
        }

        public Task<ConnectionInfo> GetAsync(Guid connectionId, CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<ConnectionInfo>($"api/v3/connections/{connectionId}", null, cancellationToken);
        }

        public Task RestartAsync(Guid connectionId, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<object>($"api/v3/connections/{connectionId}/restart", null, cancellationToken);
        }
    }
}
