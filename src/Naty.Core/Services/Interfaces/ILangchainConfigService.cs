using System.Threading;
using Naty.Core.Models;
using System.Threading.Tasks;

namespace Naty.Core.Services.Interfaces
{
    /// <summary>Reads and updates the company AI (Langchain) configuration (API v2 <c>/config</c>).</summary>
    public interface ILangchainConfigService
    {
        /// <summary>Requires the <c>read:langchain-config</c> scope.</summary>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<LangchainConfigResponse> GetAsync(CancellationToken cancellationToken = default);

        /// <summary>Requires the <c>update:langchain-config</c> scope.</summary>
        /// <param name="request">The fields to change; properties left null are not sent.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        Task<LangchainConfigResponse> UpdateAsync(UpdateLangchainConfigRequest request, CancellationToken cancellationToken = default);
    }
}
