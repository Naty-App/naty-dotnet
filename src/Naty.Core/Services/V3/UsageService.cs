using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class UsageService : V3ServiceBase, IUsageService
    {
        public UsageService(IV3HttpClient client) : base(client) { }
        public UsageService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<UsageInfo> GetAsync(CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<UsageInfo>("api/v3/usage", null, cancellationToken);
        }
    }
}
