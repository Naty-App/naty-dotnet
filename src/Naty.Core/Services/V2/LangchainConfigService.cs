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

        public Task<LangchainConfigResponse> GetAsync() => _client.GetLangchainConfigAsync();

        public Task<LangchainConfigResponse> UpdateAsync(UpdateLangchainConfigRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            return _client.UpdateLangchainConfigAsync(request);
        }
    }
}
