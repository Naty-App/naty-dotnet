using System.Threading;
using Microsoft.Extensions.Logging;
using Naty.Core.Interfaces;
using Naty.Core.Models.V3;
using Naty.Core.Services.V3.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3
{
    public sealed class TagService : V3ServiceBase, ITagService
    {
        public TagService(IV3HttpClient client) : base(client) { }
        public TagService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<TagInfo>> ListAsync(TagFilter filter, CancellationToken cancellationToken = default)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<TagInfo>("api/v3/tags", query, cancellationToken);
        }

        public Task<TagInfo> CreateAsync(TagRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<TagRequest, TagInfo>("api/v3/tags", request, cancellationToken);
        }

        public Task<TagInfo> UpdateAsync(Guid tagId, TagRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PutAsync<TagRequest, TagInfo>($"api/v3/tags/{tagId}", request, cancellationToken);
        }

        public Task DeleteAsync(Guid tagId, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync($"api/v3/tags/{tagId}", cancellationToken);
        }
    }
}
