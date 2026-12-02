using System.Threading;
using Naty.Core.Models.V3;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IUsageService
    {
        Task<UsageInfo> GetAsync(CancellationToken cancellationToken = default);
    }
}
