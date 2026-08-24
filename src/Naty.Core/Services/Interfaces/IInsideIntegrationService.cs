using Naty.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.Interfaces
{
    public interface IInsideIntegrationService
    {
        Task<IEnumerable<InsideTemplateInfo>> ListTemplatesAsync(InsideTemplateListRequest request);
        Task<InsideMessageResponse> SendTemplateAsync(InsideTemplateMessageRequest request);
        Task<InsideMessageResponse> SendMessageAsync(InsideFreeMessageRequest request);
    }
}
