using System;

namespace Naty.Core.Models.V3
{
    public class TagInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public string Origin { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TagRequest
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public string Origin { get; set; }
    }
}
