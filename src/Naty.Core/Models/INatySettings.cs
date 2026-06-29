namespace Naty.Core.Models
{
    public interface INatySettings
    {
        string BaseUrl { get; set; }
        string JwtToken { get; set; }
        int MaxMsgInterval { get; set; }
        int MinMsgInterval { get; set; }
        string Name { get; }
        int Retry { get; set; }
    }
}