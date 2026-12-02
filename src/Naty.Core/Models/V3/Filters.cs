using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class PaginationRequest
    {
        public int? Page { get; set; }
        public int? Limit { get; set; }

        public virtual Dictionary<string, string> ToQueryParams()
        {
            var dict = new Dictionary<string, string>();
            if (Page.HasValue) dict["page"] = Page.Value.ToString();
            if (Limit.HasValue) dict["limit"] = Limit.Value.ToString();
            return dict;
        }
    }

    public class ConnectionFilter : PaginationRequest
    {
        public string Status { get; set; }
        public string ChannelId { get; set; }
        public string Provider { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(Status)) dict["status"] = Status;
            if (!string.IsNullOrEmpty(ChannelId)) dict["channelId"] = ChannelId;
            if (!string.IsNullOrEmpty(Provider)) dict["provider"] = Provider;
            return dict;
        }
    }

    public class QueueFilter : PaginationRequest
    {
        public string OrderBy { get; set; }
        public string OrderDir { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(OrderBy)) dict["orderBy"] = OrderBy;
            if (!string.IsNullOrEmpty(OrderDir)) dict["orderDir"] = OrderDir;
            return dict;
        }
    }

    public class UserFilter : PaginationRequest
    {
        public string Status { get; set; }
        public string Profile { get; set; }
        public string QueueId { get; set; }
        public string Search { get; set; }
        public string OrderBy { get; set; }
        public string OrderDir { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(Status)) dict["status"] = Status;
            if (!string.IsNullOrEmpty(Profile)) dict["profile"] = Profile;
            if (!string.IsNullOrEmpty(QueueId)) dict["queueId"] = QueueId;
            if (!string.IsNullOrEmpty(Search)) dict["search"] = Search;
            if (!string.IsNullOrEmpty(OrderBy)) dict["orderBy"] = OrderBy;
            if (!string.IsNullOrEmpty(OrderDir)) dict["orderDir"] = OrderDir;
            return dict;
        }
    }

    public class TagFilter : PaginationRequest
    {
        public string Origin { get; set; }
        public string Search { get; set; }
        public string OrderBy { get; set; }
        public string OrderDir { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(Origin)) dict["origin"] = Origin;
            if (!string.IsNullOrEmpty(Search)) dict["search"] = Search;
            if (!string.IsNullOrEmpty(OrderBy)) dict["orderBy"] = OrderBy;
            if (!string.IsNullOrEmpty(OrderDir)) dict["orderDir"] = OrderDir;
            return dict;
        }
    }

    public class ContactFilter : PaginationRequest
    {
        public string Search { get; set; }
        public string TagId { get; set; }
        public string ChannelId { get; set; }
        public bool? IsVerified { get; set; }
        public bool? IsArchived { get; set; }
        public string OrderBy { get; set; }
        public string OrderDir { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(Search)) dict["search"] = Search;
            if (!string.IsNullOrEmpty(TagId)) dict["tagId"] = TagId;
            if (!string.IsNullOrEmpty(ChannelId)) dict["channelId"] = ChannelId;
            if (IsVerified.HasValue) dict["isVerified"] = IsVerified.Value.ToString().ToLowerInvariant();
            if (IsArchived.HasValue) dict["isArchived"] = IsArchived.Value.ToString().ToLowerInvariant();
            if (!string.IsNullOrEmpty(OrderBy)) dict["orderBy"] = OrderBy;
            if (!string.IsNullOrEmpty(OrderDir)) dict["orderDir"] = OrderDir;
            return dict;
        }
    }

    public class TicketFilter : PaginationRequest
    {
        public string Status { get; set; }
        public string QueueId { get; set; }
        public string UserId { get; set; }
        public string ChannelId { get; set; }
        public string ContactId { get; set; }
        public string TagId { get; set; }
        public string CreatedAtFrom { get; set; }
        public string CreatedAtTo { get; set; }
        public string OrderBy { get; set; }
        public string OrderDir { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(Status)) dict["status"] = Status;
            if (!string.IsNullOrEmpty(QueueId)) dict["queueId"] = QueueId;
            if (!string.IsNullOrEmpty(UserId)) dict["userId"] = UserId;
            if (!string.IsNullOrEmpty(ChannelId)) dict["channelId"] = ChannelId;
            if (!string.IsNullOrEmpty(ContactId)) dict["contactId"] = ContactId;
            if (!string.IsNullOrEmpty(TagId)) dict["tagId"] = TagId;
            if (!string.IsNullOrEmpty(CreatedAtFrom)) dict["createdAtFrom"] = CreatedAtFrom;
            if (!string.IsNullOrEmpty(CreatedAtTo)) dict["createdAtTo"] = CreatedAtTo;
            if (!string.IsNullOrEmpty(OrderBy)) dict["orderBy"] = OrderBy;
            if (!string.IsNullOrEmpty(OrderDir)) dict["orderDir"] = OrderDir;
            return dict;
        }
    }

    public class CampaignFilterV3 : PaginationRequest
    {
        public string Status { get; set; }
        public string SentFrom { get; set; }
        public string CreatedAtFrom { get; set; }
        public string CreatedAtTo { get; set; }
        public string OrderBy { get; set; }
        public string OrderDir { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(Status)) dict["status"] = Status;
            if (!string.IsNullOrEmpty(SentFrom)) dict["sentFrom"] = SentFrom;
            if (!string.IsNullOrEmpty(CreatedAtFrom)) dict["createdAtFrom"] = CreatedAtFrom;
            if (!string.IsNullOrEmpty(CreatedAtTo)) dict["createdAtTo"] = CreatedAtTo;
            if (!string.IsNullOrEmpty(OrderBy)) dict["orderBy"] = OrderBy;
            if (!string.IsNullOrEmpty(OrderDir)) dict["orderDir"] = OrderDir;
            return dict;
        }
    }

    public class TicketMessagesFilter : PaginationRequest
    {
        public string OrderDir { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(OrderDir)) dict["orderDir"] = OrderDir;
            return dict;
        }
    }
}
