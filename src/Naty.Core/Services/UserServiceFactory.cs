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
    internal sealed class UserServiceFactory : IUserService
    {
        private readonly IUserService _userService;

        public UserServiceFactory(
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
                    _userService = new V2.UserService(client, settings, logger);
                    break;
                default:
                    _userService = new V2.UserService(client, settings, logger);
                    break;
            }
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<UserInfo>> ListAsync(CancellationToken cancellationToken = default)
        {
            return await _userService.ListAsync(cancellationToken);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<UserInfo>> ListAsync(IRequestOptions options, CancellationToken cancellationToken = default)
        {
            return await _userService.ListAsync(options, cancellationToken);
        }
    }
}
