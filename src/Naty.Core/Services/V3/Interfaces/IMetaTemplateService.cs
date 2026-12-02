using System.Threading;
using Naty.Core.Models.V3;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IMetaTemplateService
    {
        Task<MetaTemplateListResult> ListAsync(MetaTemplateFilter filter, CancellationToken cancellationToken = default);
        Task<MetaTemplateInfo> GetAsync(string templateId, CancellationToken cancellationToken = default);
        Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request, CancellationToken cancellationToken = default);
        Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request, string idempotencyKey, CancellationToken cancellationToken = default);
        /// <summary>Creates the template on every connection in <see cref="MetaTemplateCreateRequest.ConnectionIds"/>. Inspect <see cref="MetaTemplateBatchResult.Status"/>: partial failures return HTTP 207 and do not throw.</summary>
        Task<MetaTemplateBatchResult> CreateBatchAsync(MetaTemplateCreateRequest request, string idempotencyKey = null, CancellationToken cancellationToken = default);
        Task<MetaTemplateInfo> UpdateAsync(string templateId, MetaTemplateUpdateRequest request, CancellationToken cancellationToken = default);
        Task<MetaTemplateDeleteResult> DeleteAsync(string templateId, CancellationToken cancellationToken = default);
    }
}
