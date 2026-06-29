using System.IO;

namespace Naty.Core.Models.V3
{
    public class MediaUploadItem
    {
        public string FileName { get; set; }
        public Stream Content { get; set; }
        public string ContentType { get; set; }

        public MediaUploadItem(string fileName, Stream content, string contentType)
        {
            FileName = fileName;
            Content = content;
            ContentType = contentType;
        }
    }
}
