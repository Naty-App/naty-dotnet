using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Commons;
using Naty.Core.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Naty.Core.Services.V2
{
    internal class QueueService : ServiceBase, IQueueService
    {
        public QueueService(
            INatyHttpClient client,
            INatySettings settings) : base(client, settings)
        {
        }

        public QueueService(
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase> logger) : base(client, settings, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<QueueResponse>> ListAsync(CancellationToken cancellationToken = default)
        {
            return await ListAsync(DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<QueueResponse>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync(ct => _client.ListQueuesAsync(ct), options, cancellationToken);

            return result.Select(x => new QueueResponse
            {
                Id = x.Id,
                Name = x.Name,
                Users = x.Users.Select(y => new UserInfo
                {
                    Id = y.Id,
                    Name = y.Name,
                    Email = y.Email,
                }),
            });
        }
    }
}
