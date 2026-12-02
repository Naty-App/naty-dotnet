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
    internal sealed class UserService : ServiceBase, IUserService
    {
        public UserService(
            INatyHttpClient client,
            INatySettings settings) : base(client, settings)
        {
        }

        public UserService(
            INatyHttpClient client,
            INatySettings settings,
            ILogger<ServiceBase> logger) : base(client, settings, logger)
        {
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<UserInfo>> ListAsync(CancellationToken cancellationToken = default)
        {
            return await ListAsync(DefaultRequestOptions, cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<UserInfo>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default)
        {
            var result = await ExecuteRequestAsync(ct => _client.ListUsersAsync(ct), options, cancellationToken);

            return result.Select(x => new UserInfo
            {
                Name = x.Name,
                Email = x.Email,
            });
        }
    }
}
