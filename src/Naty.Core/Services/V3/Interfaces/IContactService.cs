using Naty.Core.Models.V3;
using System;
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
    }
}
