using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models;

namespace Naty.Core.Services.V3
{
    public abstract class V3ServiceBase
    {
        protected readonly IV3HttpClient _client;
        protected readonly ILogger<V3ServiceBase> _logger;

        protected V3ServiceBase(IV3HttpClient client) : this(client, null)
        {
        }

        protected V3ServiceBase(IV3HttpClient client, ILogger<V3ServiceBase> logger)
        {
            _client = client;
            _logger = logger;
        }
    }
}
