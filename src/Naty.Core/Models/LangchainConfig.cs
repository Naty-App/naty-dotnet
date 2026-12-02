using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Naty.Core.Models
{
    /// <summary>Company AI (Langchain) configuration returned by <c>GET /api/v2/config</c>.</summary>
    public class LangchainConfigResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("pipelineDefault")]
        public string PipelineDefault { get; set; }

        [JsonPropertyName("llmProvider")]
        public string LlmProvider { get; set; }

        [JsonPropertyName("llmModel")]
        public string LlmModel { get; set; }

        [JsonPropertyName("maxTokens")]
        public int? MaxTokens { get; set; }

        [JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        [JsonPropertyName("systemPromptDefault")]
        public string SystemPromptDefault { get; set; }

        [JsonPropertyName("retrieverMode")]
        public string RetrieverMode { get; set; }

        [JsonPropertyName("rerankerEnabled")]
        public bool RerankerEnabled { get; set; }

        [JsonPropertyName("toolsEnabled")]
        public IEnumerable<string> ToolsEnabled { get; set; }
    }

    /// <summary>Partial update for <c>PUT /api/v2/config</c>. Properties left null are not sent.</summary>
    public class UpdateLangchainConfigRequest
    {
        [JsonPropertyName("pipelineDefault")]
        public string PipelineDefault { get; set; }

        [JsonPropertyName("llmProvider")]
        public string LlmProvider { get; set; }

        [JsonPropertyName("llmModel")]
        public string LlmModel { get; set; }

        [JsonPropertyName("maxTokens")]
        public int? MaxTokens { get; set; }

        [JsonPropertyName("systemPromptDefault")]
        public string SystemPromptDefault { get; set; }

        [JsonPropertyName("retrieverMode")]
        public string RetrieverMode { get; set; }

        [JsonPropertyName("rerankerEnabled")]
        public bool? RerankerEnabled { get; set; }

        [JsonPropertyName("toolsEnabled")]
        public IEnumerable<string> ToolsEnabled { get; set; }
    }
}
