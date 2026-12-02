using System;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class QueueInfoV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int? Position { get; set; }
        public string Color { get; set; }
        public string GreetingMessage { get; set; }
        public string InactiveMessage { get; set; }
        public int? InactiveMessageDelay { get; set; }
        public bool InactiveMessageEnabled { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<QueueUserRef> Users { get; set; }
    }

    public class QueueUserRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
