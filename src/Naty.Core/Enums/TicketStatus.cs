using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Naty.Core.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TicketStatus
    {
        [EnumMember(Value = "open")]
        Open,

        [EnumMember(Value = "pending")]
        Pending,

        [EnumMember(Value = "closed")]
        Closed
    }
}
