using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class MetaTemplateService : V3ServiceBase, IMetaTemplateService
    {
        public MetaTemplateService(IV3HttpClient client) : base(client) { }
        public MetaTemplateService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public async Task<MetaTemplateListResult> ListAsync(MetaTemplateFilter filter, CancellationToken cancellationToken = default)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            var envelope = await _client.GetEnvelopeAsync<MetaTemplateListEnvelope>("api/v3/meta/templates", query, cancellationToken);

            return new MetaTemplateListResult
            {
                Data = envelope.Data,
                Pagination = envelope.Pagination,
                Sync = envelope.Sync
            };
        }

        public Task<MetaTemplateInfo> GetAsync(string templateId, CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<MetaTemplateInfo>($"api/v3/meta/templates/{templateId}", null, cancellationToken);
        }

        public Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request, CancellationToken cancellationToken = default)
        {
            EnsureSingleConnection(request);
            return _client.PostAsync<MetaTemplateCreateRequest, MetaTemplateInfo>("api/v3/meta/templates", request, cancellationToken);
        }

        public Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
        {
            EnsureSingleConnection(request);
            var headers = string.IsNullOrEmpty(idempotencyKey)
                ? null
                : new Dictionary<string, string> { ["Idempotency-Key"] = idempotencyKey };

            return _client.PostAsync<MetaTemplateCreateRequest, MetaTemplateInfo>(
                "api/v3/meta/templates",
                request,
                headers, cancellationToken);
        }

        public Task<MetaTemplateBatchResult> CreateBatchAsync(MetaTemplateCreateRequest request, string idempotencyKey = null, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.ConnectionIds == null || !request.ConnectionIds.Any())
                throw new ArgumentException("ConnectionIds must contain at least one connection.", nameof(request));
            if (!string.IsNullOrEmpty(request.ConnectionId))
                throw new ArgumentException("Set either ConnectionId or ConnectionIds, not both.", nameof(request));

            return _client.PostAsync<MetaTemplateCreateRequest, MetaTemplateBatchResult>(
                "api/v3/meta/templates", request, BuildIdempotencyHeaders(idempotencyKey), cancellationToken);
        }

        private static void EnsureSingleConnection(MetaTemplateCreateRequest request)
        {
            if (request?.ConnectionIds != null && request.ConnectionIds.Any())
                throw new ArgumentException("ConnectionIds creates several templates; use CreateBatchAsync.", nameof(request));
        }

        private static Dictionary<string, string> BuildIdempotencyHeaders(string idempotencyKey) =>
            string.IsNullOrEmpty(idempotencyKey) ? null : new Dictionary<string, string> { ["Idempotency-Key"] = idempotencyKey };

        public Task<MetaTemplateInfo> UpdateAsync(string templateId, MetaTemplateUpdateRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PatchAsync<MetaTemplateUpdateRequest, MetaTemplateInfo>($"api/v3/meta/templates/{templateId}", request, cancellationToken);
        }

        public Task<MetaTemplateDeleteResult> DeleteAsync(string templateId, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync<MetaTemplateDeleteResult>($"api/v3/meta/templates/{templateId}", cancellationToken);
        }
    }
}
