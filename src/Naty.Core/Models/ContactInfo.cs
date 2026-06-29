using System.Collections.Generic;

namespace Naty.Core.Models
{
    public sealed class ContactInfo
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string TreatmentName { get; set; }

        public IDictionary<string, string> CustomFieldRequests { get; set; } = null;

        public IEnumerable<string> Tags { get; set; } = null;
    }
}
