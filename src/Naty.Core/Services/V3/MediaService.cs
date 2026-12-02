using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class MediaService : V3ServiceBase, IMediaService
    {
        public MediaService(IV3HttpClient client) : base(client) { }
        public MediaService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<IEnumerable<UploadMediaResponse>> UploadAsync(IEnumerable<MediaUploadItem> items, CancellationToken cancellationToken = default)
        {
            return _client.UploadAsync<IEnumerable<UploadMediaResponse>>("api/v3/medias", items, cancellationToken);
        }

        public Task<UploadMediaResponse> GetAsync(string mediaKey, CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<UploadMediaResponse>($"api/v3/medias/{mediaKey}", null, cancellationToken);
        }

        public Task DeleteAsync(string mediaKey, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync($"api/v3/medias/{mediaKey}", cancellationToken);
        }
    }
}
