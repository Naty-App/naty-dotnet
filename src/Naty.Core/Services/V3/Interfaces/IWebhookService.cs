using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IWebhookService
    {
        Task<PaginatedResult<WebhookInfo>> ListAsync(PaginationRequest pagination);
        Task<WebhookInfo> GetAsync(Guid webhookId);
        Task<WebhookInfo> CreateAsync(WebhookRequest request);
        Task<WebhookInfo> UpdateAsync(Guid webhookId, WebhookUpdateRequest request);
        Task DeleteAsync(Guid webhookId);
        Task TestAsync(Guid webhookId);
    }
}
