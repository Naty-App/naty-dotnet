using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class MetaTemplateService : V3ServiceBase, IMetaTemplateService
    {
        public MetaTemplateService(IV3HttpClient client) : base(client) { }
        public MetaTemplateService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public async Task<MetaTemplateListResult> ListAsync(MetaTemplateFilter filter)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            var envelope = await _client.GetEnvelopeAsync<MetaTemplateListEnvelope>("api/v3/meta/templates", query);

            return new MetaTemplateListResult
            {
                Data = envelope.Data,
                Pagination = envelope.Pagination,
                Sync = envelope.Sync
            };
        }

        public Task<MetaTemplateInfo> GetAsync(string templateId)
        {
            return _client.GetAsync<MetaTemplateInfo>($"api/v3/meta/templates/{templateId}", null);
        }

        public Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request)
        {
            return _client.PostAsync<MetaTemplateCreateRequest, MetaTemplateInfo>("api/v3/meta/templates", request);
        }

        public Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request, string idempotencyKey)
        {
            var headers = string.IsNullOrEmpty(idempotencyKey)
                ? null
                : new Dictionary<string, string> { ["Idempotency-Key"] = idempotencyKey };

            return _client.PostAsync<MetaTemplateCreateRequest, MetaTemplateInfo>(
                "api/v3/meta/templates",
                request,
                headers);
        }

        public Task<MetaTemplateInfo> UpdateAsync(string templateId, MetaTemplateUpdateRequest request)
        {
            return _client.PatchAsync<MetaTemplateUpdateRequest, MetaTemplateInfo>($"api/v3/meta/templates/{templateId}", request);
        }

        public Task<MetaTemplateDeleteResult> DeleteAsync(string templateId)
        {
            return _client.DeleteAsync<MetaTemplateDeleteResult>($"api/v3/meta/templates/{templateId}");
        }
    }
}
