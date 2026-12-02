using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class WebhookService : V3ServiceBase, IWebhookService
    {
        public WebhookService(IV3HttpClient client) : base(client) { }
        public WebhookService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<WebhookInfo>> ListAsync(PaginationRequest pagination, CancellationToken cancellationToken = default)
        {
            var query = pagination?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<WebhookInfo>("api/v3/webhooks", query, cancellationToken);
        }

        public Task<WebhookInfo> GetAsync(Guid webhookId, CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<WebhookInfo>($"api/v3/webhooks/{webhookId}", null, cancellationToken);
        }

        public Task<WebhookInfo> CreateAsync(WebhookRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<WebhookRequest, WebhookInfo>("api/v3/webhooks", request, cancellationToken);
        }

        public Task<WebhookInfo> UpdateAsync(Guid webhookId, WebhookUpdateRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PutAsync<WebhookUpdateRequest, WebhookInfo>($"api/v3/webhooks/{webhookId}", request, cancellationToken);
        }

        public Task DeleteAsync(Guid webhookId, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync($"api/v3/webhooks/{webhookId}", cancellationToken);
        }

        public Task TestAsync(Guid webhookId, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<object>($"api/v3/webhooks/{webhookId}/test", null, cancellationToken);
        }
    }
}
