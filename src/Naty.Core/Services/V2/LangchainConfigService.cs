using System.Threading;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V2
{
    internal sealed class LangchainConfigService : ILangchainConfigService
    {
        private readonly INatyHttpClient _client;

        public LangchainConfigService(INatyHttpClient client)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public Task<LangchainConfigResponse> GetAsync(CancellationToken cancellationToken = default) => _client.GetLangchainConfigAsync(cancellationToken);

        public Task<LangchainConfigResponse> UpdateAsync(UpdateLangchainConfigRequest request, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            return _client.UpdateLangchainConfigAsync(request, cancellationToken);
        }
    }
}
