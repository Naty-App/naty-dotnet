using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Naty.Core.Models
{
    public class InsideTemplateListRequest
    {
        public string ChannelId { get; set; }
        public string WhatsappId { get; set; }
        public string ExternalIntegrationId { get; set; }
    }

    public class InsideTemplateMessageRequest : InsideMessageRequestBase
    {
        public string TemplateName { get; set; }
        public IEnumerable<InsideVariable> Variables { get; set; }
        public InsideFile File { get; set; }
    }

    public class InsideFreeMessageRequest : InsideMessageRequestBase
    {
        public string Message { get; set; }
        public int? SessionControl { get; set; }
        public InsideFile File { get; set; }
    }

    public abstract class InsideMessageRequestBase : InsideTemplateListRequest
    {
        public string Number { get; set; }
        public string QueueId { get; set; }
        public string UserId { get; set; }
        public InsideContact Contact { get; set; }
    }

    public class InsideContact
    {
        [JsonPropertyName("nome")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("numero")]
        public string Number { get; set; }

        [JsonPropertyName("fone")]
        public string Phone { get; set; }

        [JsonPropertyName("documento")]
        public string Document { get; set; }

        [JsonPropertyName("codcliente")]
        public string CustomerCode { get; set; }
    }

    public class InsideVariable
    {
        [JsonPropertyName("chave")]
        public string Key { get; set; }

        [JsonPropertyName("valor")]
        public string Value { get; set; }
    }

    public class InsideFile
    {
        public Stream Content { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }

    public class InsideTemplateInfo
    {
        [JsonPropertyName("nome_template")]
        public string TemplateName { get; set; }

        [JsonPropertyName("mensagem")]
        public string Message { get; set; }

        [JsonPropertyName("tags")]
        public IEnumerable<InsideTemplateTag> Tags { get; set; }
    }

    public class InsideTemplateTag
    {
        [JsonPropertyName("variavel")]
        public string Variable { get; set; }

        [JsonPropertyName("chave")]
        public string Key { get; set; }
    }

    public class InsideMessageResponse
    {
        [JsonPropertyName("sucesso")]
        public bool Success { get; set; }

        [JsonPropertyName("mensagem")]
        public string Message { get; set; }

        [JsonPropertyName("dados")]
        public InsideMessageData Data { get; set; }

        [JsonPropertyName("erro")]
        public string Error { get; set; }
    }

    public class InsideMessageData
    {
        [JsonPropertyName("id_mensagem")]
        public string MessageId { get; set; }

        [JsonPropertyName("id_integracao")]
        public string IntegrationId { get; set; }
    }

    internal class InsideErrorResponse
    {
        [JsonPropertyName("sucesso")]
        public bool Success { get; set; }

        [JsonPropertyName("mensagem")]
        public string Message { get; set; }

        [JsonPropertyName("dados")]
        public JsonElement? Data { get; set; }

        [JsonPropertyName("erro")]
        public string Error { get; set; }
    }
}
