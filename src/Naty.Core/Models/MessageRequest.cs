using Naty.Core.Interfaces;
using System;
using System.Collections.Generic;

namespace Naty.Core.Models
{
    public sealed class MessageRequest
    {
        public Guid WhatsappId { get; set; }

        public Guid? ChannelId { get; set; }

        public List<INatyMessage> Messages { get; } = new List<INatyMessage>();
    }
}
