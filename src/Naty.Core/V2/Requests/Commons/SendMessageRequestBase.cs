using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.Commons
{
    public class SendMessageRequestBase
    {
        public SendMessageRequestBase()
        {
            Messages = new List<MessageItem>();
        }

        [JsonPropertyName("whatsappId")]
        public Guid? WhatsappId { get; set; }

        [JsonPropertyName("channelId")]
        public Guid? ChannelId { get; set; }

        [JsonPropertyName("messages")]
        public List<MessageItem> Messages { get; }


        public void AddMessage(string number, string body)
        {
            AddMessage(new MessageItem
            {
                Number = number,
                Body = body,
            });
        }

        public void AddMessage(MessageItem message)
        {
            Messages.Add(message);
        }

        public void AddRangeMessages(IEnumerable<MessageItem> messages)
        {
            Messages.AddRange(messages);
        }
    }
}
