using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface ITagService
    {
        Task<PaginatedResult<TagInfo>> ListAsync(TagFilter filter);
        Task<TagInfo> CreateAsync(TagRequest request);
        Task<TagInfo> UpdateAsync(Guid tagId, TagRequest request);
        Task DeleteAsync(Guid tagId);
    }
}
