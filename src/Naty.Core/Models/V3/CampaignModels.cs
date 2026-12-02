using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Naty.Core.Models.V3
{
    /// <summary>
    /// Campaign as returned by the API. List responses carry the schedule fields flat
    /// (<see cref="MinBatchDelay"/>, <see cref="StartTime"/>...); detail responses nest them in <see cref="Timing"/>
    /// and add <see cref="Metrics"/> and <see cref="Template"/>.
    /// </summary>
    public class CampaignInfoV3
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public string ConnectionMode { get; set; }
        public Guid? BoardId { get; set; }
        public Guid? LaneId { get; set; }
        public string SentFrom { get; set; }
        public string ConnectionType { get; set; }
        public int ScheduledMessages { get; set; }
        public int ProcessedMessages { get; set; }
        public CampaignTimingInfo Timing { get; set; }
        public CampaignMetrics Metrics { get; set; }
        public CampaignTemplateInfo Template { get; set; }
        public CampaignRef Whatsapp { get; set; }
        public CampaignRef Channel { get; set; }
        public CampaignRef Queue { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // List-only (flat) fields.
        public string TemplateName { get; set; }
        public int? MinBatchDelay { get; set; }
        public int? MaxBatchDelay { get; set; }
        public int? MinMsgInterval { get; set; }
        public int? MaxMsgInterval { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public DateTime? ScheduleStartDate { get; set; }
        public JsonElement Recurrence { get; set; }
    }

    public class CampaignRef
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    /// <summary>Template block of a campaign detail response.</summary>
    public class CampaignTemplateInfo
    {
        public string Name { get; set; }
        public string Language { get; set; }
        public JsonElement Header { get; set; }
        public JsonElement VariableMappings { get; set; }
    }

    public class CampaignTimingInfo
    {
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public DateTime? ScheduleStartDate { get; set; }
        public int? MinBatchDelay { get; set; }
        public int? MaxBatchDelay { get; set; }
        public int? MinMsgInterval { get; set; }
        public int? MaxMsgInterval { get; set; }
        public JsonElement Recurrence { get; set; }
    }
    public class CampaignMetrics
    {
        public int Scheduled { get; set; }
        public int Pending { get; set; }
        public int Sent { get; set; }
        public int Received { get; set; }
        public int Read { get; set; }
        public int InvalidNumber { get; set; }
        public int FailedToSend { get; set; }
    }

    public class CampaignRequestV3
    {
        public string Name { get; set; }
        public Guid? WhatsappId { get; set; }
        public Guid? ChannelId { get; set; }
        public string CompanyCode { get; set; }
        public Guid? QueueId { get; set; }
        public Guid? UserId { get; set; }
        public string TicketStatus { get; set; }
        public CampaignTimingRequest Timing { get; set; }
        public string GlobalBody { get; set; }
        public string GlobalMediaKey { get; set; }
        public string GlobalMediaType { get; set; }
        public string GlobalMediaName { get; set; }
        public CampaignTemplate Template { get; set; }
        public IEnumerable<CampaignMessageItem> Messages { get; set; }

        /// <summary>Recurring schedule. Not supported by instant campaigns.</summary>
        public CampaignRecurrence Recurrence { get; set; }
    }

    public class CampaignTimingRequest
    {
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public DateTime? ScheduleStartDate { get; set; }
        public int? MinBatchDelay { get; set; }
        public int? MaxBatchDelay { get; set; }
        public int? MinMsgInterval { get; set; }
        public int? MaxMsgInterval { get; set; }
    }

    public class CampaignTemplate
    {
        public string Name { get; set; }
        public string Language { get; set; }
        public CampaignTemplateHeader Header { get; set; }
    }

    public class CampaignTemplateHeader
    {
        public string Type { get; set; }
        public string MediaKey { get; set; }
        public string Text { get; set; }
        public string FileName { get; set; }
    }

    public class CampaignMessageItem
    {
        public CampaignContactItem Contact { get; set; }
        public string Body { get; set; }
        public string MediaKey { get; set; }
        public string MediaType { get; set; }
        public string MediaName { get; set; }
        public CampaignMessageTemplate Template { get; set; }
        public IEnumerable<Guid> TicketTags { get; set; }
        public bool? IsNote { get; set; }
        public string IntegrationId { get; set; }
    }

    public class CampaignContactItem
    {
        public string Number { get; set; }
        public string Name { get; set; }
        public string TreatmentName { get; set; }
        public string Email { get; set; }
        public IEnumerable<ContactExtraField> ExternalCodes { get; set; }
        public IEnumerable<ContactExtraField> CustomFields { get; set; }
        public IEnumerable<Guid> Tags { get; set; }
    }

    public class CampaignMessageTemplate
    {
        /// <summary>Positional body variables. Cannot be combined with <see cref="BodyParameters"/>.</summary>
        public IEnumerable<string> BodyVariables { get; set; }
        /// <summary>Named body parameters. Cannot be combined with <see cref="BodyVariables"/>.</summary>
        public IEnumerable<CampaignTemplateBodyParameter> BodyParameters { get; set; }
        public CampaignTemplateHeader Header { get; set; }
        public IEnumerable<CampaignTemplateButton> Buttons { get; set; }
    }

    public class CampaignTemplateButton
    {
        public int Index { get; set; }
        public string Type { get; set; }
        public string Payload { get; set; }
        public string UrlSuffix { get; set; }
    }
}
