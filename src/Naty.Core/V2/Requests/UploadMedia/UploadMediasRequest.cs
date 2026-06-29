using System.IO;

namespace Naty.Core.V2.Requests.UploadMedia
{
    public sealed class UploadMediasRequest
    {
        public string FileName { get; set; }

        public Stream FileContent { get; set; } = new MemoryStream();
    }
}
