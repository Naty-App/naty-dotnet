using System;
using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class CampaignTemplateBodyParameter
    {
        public string ParameterName { get; set; }
        public string Text { get; set; }
    }

    public static class CampaignRecurrenceFrequency
    {
        public const string Daily = "daily";
        public const string BusinessDays = "business_days";
        public const string Custom = "custom";
    }

    public static class CampaignRecurrenceIntervalUnit
    {
        public const string Day = "day";
        public const string Week = "week";
        public const string Month = "month";
    }

    public class CampaignRecurrence
    {
        /// <summary>See <see cref="CampaignRecurrenceFrequency"/>.</summary>
        public string Frequency { get; set; }
        public int? Interval { get; set; }
        /// <summary>See <see cref="CampaignRecurrenceIntervalUnit"/>.</summary>
        public string IntervalUnit { get; set; }
        /// <summary>0 (Sunday) to 6 (Saturday).</summary>
        public IEnumerable<int> Weekdays { get; set; }
        public int? DayOfMonth { get; set; }
        /// <summary>Mutually exclusive with <see cref="EndAfterOccurrences"/>.</summary>
        public DateTime? EndsAt { get; set; }
        public int? EndAfterOccurrences { get; set; }
        public int? OccurrenceNumber { get; set; }
    }
}
