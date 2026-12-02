using Naty.Core.Models.V3;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IMetaTemplateService
    {
        Task<MetaTemplateListResult> ListAsync(MetaTemplateFilter filter);
        Task<MetaTemplateInfo> GetAsync(string templateId);
        Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request);
        Task<MetaTemplateInfo> CreateAsync(MetaTemplateCreateRequest request, string idempotencyKey);
        /// <summary>Creates the template on every connection in <see cref="MetaTemplateCreateRequest.ConnectionIds"/>. Inspect <see cref="MetaTemplateBatchResult.Status"/>: partial failures return HTTP 207 and do not throw.</summary>
        Task<MetaTemplateBatchResult> CreateBatchAsync(MetaTemplateCreateRequest request, string idempotencyKey = null);
        Task<MetaTemplateInfo> UpdateAsync(string templateId, MetaTemplateUpdateRequest request);
        Task<MetaTemplateDeleteResult> DeleteAsync(string templateId);
    }
}
