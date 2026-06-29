using System.IO;

namespace Naty.Core.Models
{
    public class MediaInfo
    {
        private MediaInfo() { }

        public string Filename { get; set; }

        public Stream FileContent { get; set; }

        public static MediaInfo LoadFromFile(string path)
        {
            var filename = Path.GetFileNameWithoutExtension(path);
            var content = File.OpenRead(path);
            content.Position = 0;

            return LoadFromStream(filename, content);
        }


        public static MediaInfo LoadFromStream(string filename, Stream content)
        {
            var mediaInfo = new MediaInfo
            { 
                Filename = filename, 
                FileContent = content,
            };

            return mediaInfo;
        }
    }
}
