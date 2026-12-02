using Naty.Core.Models;
using System.Threading.Tasks;

namespace Naty.Core.Services.Interfaces
{
    /// <summary>Reads and updates the company AI (Langchain) configuration (API v2 <c>/config</c>).</summary>
    public interface ILangchainConfigService
    {
        /// <summary>Requires the <c>read:langchain-config</c> scope.</summary>
        Task<LangchainConfigResponse> GetAsync();

        /// <summary>Requires the <c>update:langchain-config</c> scope.</summary>
        Task<LangchainConfigResponse> UpdateAsync(UpdateLangchainConfigRequest request);
    }
}
