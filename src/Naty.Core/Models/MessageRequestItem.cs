using Naty.Core.Interfaces;

namespace Naty.Core.Models
{
    public class MessageRequestItem
    {
        public string Number { get; set; }

        public string IntegrationId { get; set; }        

        public ContactInfo ContactInfo { get; set; }

    }   


    public sealed class AudioMessage : MessageRequestItem, INatyMessage
    {
        public MediaInfo Media { get; set; }
    }

    public sealed class DocumentMessage: MessageRequestItem, INatyMessage
    {
        public string Message { get; set; }
        public MediaInfo Media { get; set; }
    }


    public sealed class ImageMessage: MessageRequestItem, INatyMessage
    {
        public string Message { get; set; }

        public MediaInfo Media { get; set; }
    }


    public sealed class TextMessage : MessageRequestItem, INatyMessage
    {
        public string Message { get; set; }
    }
}
