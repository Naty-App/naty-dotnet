using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Naty.Core.Models.V3
{
    public class MetaTemplateFilter : PaginationRequest
    {
        public string ConnectionId { get; set; }
        public string Status { get; set; }
        public string Category { get; set; }
        public string Language { get; set; }
        public string Search { get; set; }

        public override Dictionary<string, string> ToQueryParams()
        {
            var dict = base.ToQueryParams();
            if (!string.IsNullOrEmpty(ConnectionId)) dict["connectionId"] = ConnectionId;
            if (!string.IsNullOrEmpty(Status)) dict["status"] = Status;
            if (!string.IsNullOrEmpty(Category)) dict["category"] = Category;
            if (!string.IsNullOrEmpty(Language)) dict["language"] = Language;
            if (!string.IsNullOrEmpty(Search)) dict["search"] = Search;
            return dict;
        }
    }

    public class MetaTemplateCreateRequest
    {
        [JsonPropertyName("connectionId")]
        public string ConnectionId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("language")]
        public string Language { get; set; }

        [JsonPropertyName("variableType")]
        public string VariableType { get; set; }

        [JsonPropertyName("parameterFormat")]
        public string ParameterFormat { get; set; }

        [JsonPropertyName("header")]
        public string Header { get; set; }

        [JsonPropertyName("bodyText")]
        public string BodyText { get; set; }

        [JsonPropertyName("body")]
        public string Body { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("footer")]
        public string Footer { get; set; }

        [JsonPropertyName("buttons")]
        public IEnumerable<MetaTemplateButton> Buttons { get; set; }

        [JsonPropertyName("components")]
        public IEnumerable<MetaTemplateComponent> Components { get; set; }

        [JsonPropertyName("mediaSample")]
        public object MediaSample { get; set; }

        [JsonPropertyName("media")]
        public object Media { get; set; }

        [JsonPropertyName("allowCategoryChange")]
        public bool? AllowCategoryChange { get; set; }
    }

    public class MetaTemplateUpdateRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("language")]
        public string Language { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("qualityRating")]
        public string QualityRating { get; set; }

        [JsonPropertyName("qualityScore")]
        public string QualityScore { get; set; }

        [JsonPropertyName("parameterFormat")]
        public string ParameterFormat { get; set; }

        [JsonPropertyName("header")]
        public string Header { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("body")]
        public string Body { get; set; }

        [JsonPropertyName("bodyText")]
        public string BodyText { get; set; }

        [JsonPropertyName("footer")]
        public string Footer { get; set; }

        [JsonPropertyName("buttons")]
        public IEnumerable<MetaTemplateButton> Buttons { get; set; }

        [JsonPropertyName("components")]
        public IEnumerable<MetaTemplateComponent> Components { get; set; }

        [JsonPropertyName("raw")]
        public Dictionary<string, object> Raw { get; set; }

        [JsonPropertyName("isActive")]
        public bool? IsActive { get; set; }

        [JsonPropertyName("templateGroupId")]
        public string TemplateGroupId { get; set; }

        [JsonPropertyName("version")]
        public int? Version { get; set; }

        [JsonPropertyName("versionLabel")]
        public string VersionLabel { get; set; }
    }

    public class MetaTemplateComponent
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("format")]
        public string Format { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("example")]
        public Dictionary<string, object> Example { get; set; }

        [JsonPropertyName("buttons")]
        public IEnumerable<MetaTemplateButton> Buttons { get; set; }

        [JsonExtensionData]
        public Dictionary<string, JsonElement> ExtensionData { get; set; }
    }

    public class MetaTemplateButton
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonExtensionData]
        public Dictionary<string, JsonElement> ExtensionData { get; set; }
    }

    public class MetaTemplateInfo
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid ConnectionId { get; set; }
        public string WabaId { get; set; }
        public string MetaTemplateId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Language { get; set; }
        public string Status { get; set; }
        public string QualityRating { get; set; }
        public string QualityScore { get; set; }
        public IEnumerable<MetaTemplateComponent> Components { get; set; }
        public Dictionary<string, object> Raw { get; set; }
        public bool IsActive { get; set; }
        public string TemplateGroupId { get; set; }
        public int Version { get; set; }
        public string VersionLabel { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class MetaTemplateListResult : PaginatedResult<MetaTemplateInfo>
    {
        public MetaTemplateListSyncSummary Sync { get; set; }
    }

    public class MetaTemplateListSyncSummary
    {
        public string Status { get; set; }
        public DateTime AttemptedAt { get; set; }
        public IEnumerable<MetaTemplateConnectionSyncResult> Connections { get; set; }
    }

    public class MetaTemplateConnectionSyncResult
    {
        public Guid ConnectionId { get; set; }
        public string ApiMetaConnectionId { get; set; }
        public string Status { get; set; }
        public int? Created { get; set; }
        public int? Updated { get; set; }
        public int? Inactivated { get; set; }
        public int? Active { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }

    public class MetaTemplateDeleteResult
    {
        public Guid Id { get; set; }
        public string MetaTemplateId { get; set; }
        public bool Deleted { get; set; }
    }

    public class MetaTemplateListEnvelope
    {
        public bool Success { get; set; }
        public string RequestId { get; set; }
        public IEnumerable<MetaTemplateInfo> Data { get; set; }
        public PaginationInfo Pagination { get; set; }
        public MetaTemplateListSyncSummary Sync { get; set; }
    }
}
