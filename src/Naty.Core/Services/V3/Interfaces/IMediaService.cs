using System.Threading;
using Naty.Core.Models.V3;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IMediaService
    {
        Task<IEnumerable<UploadMediaResponse>> UploadAsync(IEnumerable<MediaUploadItem> items, CancellationToken cancellationToken = default);
        Task<UploadMediaResponse> GetAsync(string mediaKey, CancellationToken cancellationToken = default);
        Task DeleteAsync(string mediaKey, CancellationToken cancellationToken = default);
    }
}
