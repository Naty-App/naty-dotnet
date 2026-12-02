using Naty.Core.Models.V3;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Naty.Core.Services.V3.Interfaces
{
    public interface IContactService
    {
        Task<PaginatedResult<ContactInfoV3>> ListAsync(ContactFilter filter);
        Task<ContactInfoV3> GetAsync(Guid contactId);
        Task<ContactInfoV3> CreateAsync(ContactRequest request);
        Task<ContactInfoV3> UpdateAsync(Guid contactId, ContactRequest request);
        Task<ContactInfoV3> PatchAsync(Guid contactId, ContactRequest request);
        Task DeleteAsync(Guid contactId);

        /// <summary>Blocks a contact, optionally until a future date.</summary>
        Task<ContactInfoV3> BlockAsync(Guid contactId, ContactBlockRequest request = null);
        Task<ContactInfoV3> UnblockAsync(Guid contactId);
        Task<ContactInfoV3> ArchiveAsync(Guid contactId);
        Task<ContactInfoV3> UnarchiveAsync(Guid contactId);

        Task<IEnumerable<ContactAttachmentInfo>> ListAttachmentsAsync(Guid contactId);
        /// <summary>Uploads up to 10 files (50 MB each) as contact attachments; returns the full attachment list.</summary>
        Task<IEnumerable<ContactAttachmentInfo>> UploadAttachmentsAsync(Guid contactId, IEnumerable<MediaUploadItem> items);
        Task DeleteAttachmentAsync(Guid contactId, Guid attachmentId);
    }
}
