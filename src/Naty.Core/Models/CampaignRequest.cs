using Naty.Core.Enums;
using Naty.Core.Interfaces;
using System.Collections.Generic;
using System;

namespace Naty.Core.Models
{
    public class CampaignRequest
    {
        public Guid? WhatsappId { get; set; }

        public Guid? ChannelId { get; set; }

        public string? CompanyCode { get; set; }

        public string Name { get; set; }

        public Guid? QueueId { get; set; }

        public Guid? UserId { get; set; }

        public string GlobalBody { get; set; }

        public MediaInfo GlobalMedia { get; set; }

        public string GlobalMediaType { get; set; }

        public TicketStatus? TicketStatus { get; set; }

        public string TemplateName { get; set; }

        public DateTime? ScheduleStartDate { get; set; }

        public int? TimezoneOffset { get; set; }

        public bool? IsCampaignLogActive { get; set; }

        public List<INatyMessage> Messages { get; } = new List<INatyMessage>();
    }
}
