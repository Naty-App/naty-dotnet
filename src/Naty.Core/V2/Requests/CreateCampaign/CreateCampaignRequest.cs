using Naty.Core.V2.Requests.Commons;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.V2.Requests.CreateCampaign
{
    public class CreateCampaignRequest
    {
        public CreateCampaignRequest()
        {
            Messages = new List<MessageItem>();
            Medias = new List<CampaingMediasRequest>();
        }

        [JsonPropertyName("whatsappId")]
        public Guid? WhatsappId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("userId")]
        public Guid? UserId { get; set; }

        [JsonPropertyName("queueId")]
        public Guid? QueueId { get; set; }

        [JsonPropertyName("channelId")]
        public Guid? ChannelId { get; set; }

        [JsonPropertyName("companyCode")]
        public string? CompanyCode { get; set; }

        [JsonPropertyName("globalBody")]
        public string GlobalBody { get; set; }

        [JsonPropertyName("globalMediaKey")]
        public string GlobalMediaKey { get; set; }

        [JsonPropertyName("globalMediaType")]
        public string GlobalMediaType { get; set; }

        [JsonPropertyName("minBatchDelay")]
        public int? MinBatchDelay { get; set; }

        [JsonPropertyName("maxBatchDelay")]
        public int? MaxBatchDelay { get; set; }

        [JsonPropertyName("startTime")]
        public string StartTime { get; set; }

        [JsonPropertyName("endTime")]
        public string EndTime { get; set; }

        [JsonPropertyName("minMsgInterval")]
        public int? MinMsgInterval { get; set; }

        [JsonPropertyName("maxMsgInterval")]
        public int? MaxMsgInterval { get; set; }

        [JsonPropertyName("ticketStatus")]
        public string TicketStatus { get; set; }

        [JsonPropertyName("templateName")]
        public string TemplateName { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("messageOrder")]
        public int? MessageOrder { get; set; }

        [JsonPropertyName("scheduleStartDate")]
        public DateTime? ScheduleStartDate { get; set; }

        [JsonPropertyName("timezoneOffset")]
        public int? TimezoneOffset { get; set; }

        [JsonPropertyName("isCampaignLogActive")]
        public bool? IsCampaignLogActive { get; set; }

        [JsonPropertyName("messages")]
        public List<MessageItem> Messages { get; set; }

        [JsonPropertyName("medias")]
        public List<CampaingMediasRequest> Medias { get; set; }

        public void AddMessage(MessageItem message)
        {
            Messages.Add(message);
        }

        public void AddRangeMessages(IEnumerable<MessageItem> messages)
        {
            Messages.AddRange(messages);
        }

        public void AddMedias(CampaingMediasRequest message)
        {
            Medias.Add(message);
        }

        public void AddRangeMedias(IEnumerable<CampaingMediasRequest> medias)
        {
            Medias.AddRange(medias);
        }
    }
}
