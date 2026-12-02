using System.Threading;
using Naty.Core.Models.V3;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IContactService
    {
        Task<PaginatedResult<ContactInfoV3>> ListAsync(ContactFilter filter, CancellationToken cancellationToken = default);
        Task<ContactInfoV3> GetAsync(Guid contactId, CancellationToken cancellationToken = default);
        Task<ContactInfoV3> CreateAsync(ContactRequest request, CancellationToken cancellationToken = default);
        Task<ContactInfoV3> UpdateAsync(Guid contactId, ContactRequest request, CancellationToken cancellationToken = default);
        Task<ContactInfoV3> PatchAsync(Guid contactId, ContactRequest request, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid contactId, CancellationToken cancellationToken = default);

        /// <summary>Blocks a contact, optionally until a future date.</summary>
        Task<ContactInfoV3> BlockAsync(Guid contactId, ContactBlockRequest request = null, CancellationToken cancellationToken = default);
        Task<ContactInfoV3> UnblockAsync(Guid contactId, CancellationToken cancellationToken = default);
        Task<ContactInfoV3> ArchiveAsync(Guid contactId, CancellationToken cancellationToken = default);
        Task<ContactInfoV3> UnarchiveAsync(Guid contactId, CancellationToken cancellationToken = default);

        Task<IEnumerable<ContactAttachmentInfo>> ListAttachmentsAsync(Guid contactId, CancellationToken cancellationToken = default);
        /// <summary>Uploads up to 10 files (50 MB each) as contact attachments; returns the full attachment list.</summary>
        Task<IEnumerable<ContactAttachmentInfo>> UploadAttachmentsAsync(Guid contactId, IEnumerable<MediaUploadItem> items, CancellationToken cancellationToken = default);
        Task DeleteAttachmentAsync(Guid contactId, Guid attachmentId, CancellationToken cancellationToken = default);
    }
}
