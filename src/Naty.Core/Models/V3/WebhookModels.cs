using System;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class WebhookInfo
    {
        public Guid Id { get; set; }
        public string Endpoint { get; set; }
        public IEnumerable<string> Triggers { get; set; }
        public bool IsActive { get; set; }
        /// <summary>Masked as "***" by the API when a secret is configured.</summary>
        public string Secret { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class WebhookRequest
    {
        public string Endpoint { get; set; }
        public IEnumerable<string> Triggers { get; set; }
        public string Secret { get; set; }
    }

    public class WebhookUpdateRequest
    {
        public string Endpoint { get; set; }
        public IEnumerable<string> Triggers { get; set; }
        public string Secret { get; set; }
        public bool? IsActive { get; set; }
    }
}
