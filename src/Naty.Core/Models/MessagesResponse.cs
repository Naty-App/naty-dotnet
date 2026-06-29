namespace Naty.Core.Models
{
    public class MessagesResponse
    {
        public bool Success { get; set; }

        public string Error { get; set; }

        public MessageRequest Message {get; set;}
    }
}
