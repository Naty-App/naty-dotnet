namespace Naty.Core.Models.V3
{
    /// <summary>Result of <c>GET /api/v3</c>.</summary>
    public class HealthInfo
    {
        public string Version { get; set; }
        public string Status { get; set; }
    }
}
