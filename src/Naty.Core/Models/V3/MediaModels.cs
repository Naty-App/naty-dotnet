namespace Naty.Core.Models.V3
{
    public class UploadMediaResponse
    {
        public string MediaKey { get; set; }
        public string MediaType { get; set; }
        public string MediaName { get; set; }
        public string MediaUrl { get; set; }
        public long? Size { get; set; }
        public string MimeType { get; set; }
        public string ThumbnailUrl { get; set; }
    }
}
