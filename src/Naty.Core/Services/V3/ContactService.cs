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

        public Task<PaginatedResult<ContactInfoV3>> ListAsync(ContactFilter filter)
        {
            var query = filter?.ToQueryParams() ?? new Dictionary<string, string>();
            return _client.GetPagedAsync<ContactInfoV3>("api/v3/contacts", query);
        }

        public Task<ContactInfoV3> GetAsync(Guid contactId)
        {
            return _client.GetAsync<ContactInfoV3>($"api/v3/contacts/{contactId}", null);
        }

        public Task<ContactInfoV3> CreateAsync(ContactRequest request)
        {
            return _client.PostAsync<ContactRequest, ContactInfoV3>("api/v3/contacts", request);
        }

        public Task<ContactInfoV3> UpdateAsync(Guid contactId, ContactRequest request)
        {
            return _client.PutAsync<ContactRequest, ContactInfoV3>($"api/v3/contacts/{contactId}", request);
        }

        public Task<ContactInfoV3> PatchAsync(Guid contactId, ContactRequest request)
        {
            return _client.PatchAsync<ContactRequest, ContactInfoV3>($"api/v3/contacts/{contactId}", request);
        }

        public Task DeleteAsync(Guid contactId)
        {
            return _client.DeleteAsync($"api/v3/contacts/{contactId}");
        }
    }
}
