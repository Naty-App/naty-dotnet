using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IWebhookService
    {
        Task<PaginatedResult<WebhookInfo>> ListAsync(PaginationRequest pagination, CancellationToken cancellationToken = default);
        Task<WebhookInfo> GetAsync(Guid webhookId, CancellationToken cancellationToken = default);
        Task<WebhookInfo> CreateAsync(WebhookRequest request, CancellationToken cancellationToken = default);
        Task<WebhookInfo> UpdateAsync(Guid webhookId, WebhookUpdateRequest request, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid webhookId, CancellationToken cancellationToken = default);
        Task TestAsync(Guid webhookId, CancellationToken cancellationToken = default);
    }
}
