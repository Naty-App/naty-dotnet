using System;

namespace Naty.Core.Models
{
    public sealed class WhatsappResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Status { get; set; }

        public Guid? ChannelId { get; set; }
    }
}
