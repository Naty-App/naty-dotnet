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
    public sealed class ContactService : V3ServiceBase, IContactService
    {
        public ContactService(IV3HttpClient client) : base(client) { }
        public ContactService(IV3HttpClient client, ILogger<V3ServiceBase> logger) : base(client, logger) { }

        public Task<PaginatedResult<ContactInfoV3>> ListAsync(ContactFilter filter, CancellationToken cancellationToken = default)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<ContactInfoV3>("api/v3/contacts", query, cancellationToken);
        }

        public Task<ContactInfoV3> GetAsync(Guid contactId, CancellationToken cancellationToken = default)
        {
            return _client.GetAsync<ContactInfoV3>($"api/v3/contacts/{contactId}", null, cancellationToken);
        }

        public Task<ContactInfoV3> CreateAsync(ContactRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<ContactRequest, ContactInfoV3>("api/v3/contacts", request, cancellationToken);
        }

        public Task<ContactInfoV3> UpdateAsync(Guid contactId, ContactRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PutAsync<ContactRequest, ContactInfoV3>($"api/v3/contacts/{contactId}", request, cancellationToken);
        }

        public Task<ContactInfoV3> PatchAsync(Guid contactId, ContactRequest request, CancellationToken cancellationToken = default)
        {
            return _client.PatchAsync<ContactRequest, ContactInfoV3>($"api/v3/contacts/{contactId}", request, cancellationToken);
        }

        public Task DeleteAsync(Guid contactId, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync($"api/v3/contacts/{contactId}", cancellationToken);
        }

        public Task<ContactInfoV3> BlockAsync(Guid contactId, ContactBlockRequest request = null, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<ContactBlockRequest, ContactInfoV3>(
                $"api/v3/contacts/{contactId}/block", request ?? new ContactBlockRequest(), cancellationToken);
        }

        public Task<ContactInfoV3> UnblockAsync(Guid contactId, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<object, ContactInfoV3>($"api/v3/contacts/{contactId}/unblock", new object(), cancellationToken);
        }

        public Task<ContactInfoV3> ArchiveAsync(Guid contactId, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<object, ContactInfoV3>($"api/v3/contacts/{contactId}/archive", new object(), cancellationToken);
        }

        public Task<ContactInfoV3> UnarchiveAsync(Guid contactId, CancellationToken cancellationToken = default)
        {
            return _client.PostAsync<object, ContactInfoV3>($"api/v3/contacts/{contactId}/unarchive", new object(), cancellationToken);
        }

        public async Task<IEnumerable<ContactAttachmentInfo>> ListAttachmentsAsync(Guid contactId, CancellationToken cancellationToken = default)
        {
            return await _client.GetAsync<List<ContactAttachmentInfo>>($"api/v3/contacts/{contactId}/attachments", null, cancellationToken);
        }

        public async Task<IEnumerable<ContactAttachmentInfo>> UploadAttachmentsAsync(Guid contactId, IEnumerable<MediaUploadItem> items, CancellationToken cancellationToken = default)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            return await _client.UploadAsync<List<ContactAttachmentInfo>>(
                $"api/v3/contacts/{contactId}/attachments", "attachments", items, cancellationToken);
        }

        public Task DeleteAttachmentAsync(Guid contactId, Guid attachmentId, CancellationToken cancellationToken = default)
        {
            return _client.DeleteAsync($"api/v3/contacts/{contactId}/attachments/{attachmentId}", cancellationToken);
        }
    }
}
