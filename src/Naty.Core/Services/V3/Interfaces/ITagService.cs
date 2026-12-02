using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface ITagService
    {
        Task<PaginatedResult<TagInfo>> ListAsync(TagFilter filter, CancellationToken cancellationToken = default);
        Task<TagInfo> CreateAsync(TagRequest request, CancellationToken cancellationToken = default);
        Task<TagInfo> UpdateAsync(Guid tagId, TagRequest request, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid tagId, CancellationToken cancellationToken = default);
    }
}
