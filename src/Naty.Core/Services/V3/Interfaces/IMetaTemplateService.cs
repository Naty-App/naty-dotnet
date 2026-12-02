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
        Task<MetaTemplateInfo> UpdateAsync(string templateId, MetaTemplateUpdateRequest request);
        Task<MetaTemplateDeleteResult> DeleteAsync(string templateId);
    }
}
