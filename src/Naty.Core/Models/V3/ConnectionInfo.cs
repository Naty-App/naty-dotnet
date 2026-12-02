using System;

namespace Naty.Core.Models.V3
{
    public class ConnectionInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Number { get; set; }
        public string Status { get; set; }
        public string Provider { get; set; }
        public bool IsDefault { get; set; }
        public Guid? ChannelId { get; set; }
        public string CompanyCode { get; set; }
        /// <summary>Battery level as reported by the device (the API sends a string).</summary>
        public string Battery { get; set; }
        public bool? Plugged { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
