using Naty.Core.Models.V3;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IMediaService
    {
        Task<IEnumerable<UploadMediaResponse>> UploadAsync(IEnumerable<MediaUploadItem> items);
        Task<UploadMediaResponse> GetAsync(string mediaKey);
        Task DeleteAsync(string mediaKey);
    }
}
