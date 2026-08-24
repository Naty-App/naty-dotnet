using FluentAssertions;
using Naty.Core.Models;
using Naty.Core.Models.V3;
using Naty.Core.Services.Inside;
using Naty.Core.Services.V3;
using Naty.Core.V3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Naty.Core.Tests.Http
{
    public class HttpClientContractTests
    {
        [Fact]
        public async Task MetaTemplateCreateAsync_SendsJsonBodyAndIdempotencyKey()
        {
            using var server = new SingleRequestServer();
            var serverTask = server.HandleOnceAsync(request =>
            {
                request.Method.Should().Be("POST");
                request.Path.Should().Be("/api/v3/meta/templates");
                request.Headers["Authorization"].Should().Be("Bearer test-token");
                request.Headers["Idempotency-Key"].Should().Be("idem-123");
                request.Body.Should().Contain("\"connectionId\":\"connection-1\"");
                request.Body.Should().Contain("\"name\":\"boas_vindas\"");
                request.Body.Should().Contain("\"bodyText\":\"Ola {{1}}\"");

                return JsonResponse(
                    "{\"success\":true,\"requestId\":\"req-1\",\"data\":{\"id\":\"11111111-1111-4111-8111-111111111111\",\"companyId\":\"22222222-2222-4222-8222-222222222222\",\"connectionId\":\"33333333-3333-4333-8333-333333333333\",\"name\":\"boas_vindas\",\"category\":\"UTILITY\",\"language\":\"pt_BR\",\"status\":\"PENDING\",\"components\":[],\"raw\":{},\"isActive\":true,\"version\":1}}");
            });

            var httpClient = new V3HttpClient(new Uri(server.BaseUrl), "test-token");
            var service = new MetaTemplateService(httpClient);

            var result = await service.CreateAsync(
                new MetaTemplateCreateRequest
                {
                    ConnectionId = "connection-1",
                    Name = "boas_vindas",
                    Category = "UTILITY",
                    Language = "pt_BR",
                    BodyText = "Ola {{1}}"
                },
                "idem-123");

            await serverTask;
            result.Name.Should().Be("boas_vindas");
            result.Status.Should().Be("PENDING");
        }

        [Fact]
        public async Task InsideSendTemplateAsync_SendsMultipartContract()
        {
            using var server = new SingleRequestServer();
            var serverTask = server.HandleOnceAsync(request =>
            {
                request.Method.Should().Be("POST");
                request.Path.Should().Be("/webhook/enviarmensagem");
                request.Headers["Authorization"].Should().Be("Bearer inside-token");
                request.Headers["Content-Type"].Should().StartWith("multipart/form-data; boundary=");
                request.Body.Should().Contain("name=canal_id");
                request.Body.Should().Contain("channel-1");
                request.Body.Should().Contain("name=plataforma_id");
                request.Body.Should().Contain("whatsapp-1");
                request.Body.Should().Contain("name=numero");
                request.Body.Should().Contain("554531253000");
                request.Body.Should().Contain("name=nome_template");
                request.Body.Should().Contain("template_confirmacao");
                request.Body.Should().Contain("name=variaveis");
                request.Body.Should().Contain("\"chave\":\"CLI_NAME\"");
                request.Body.Should().Contain("\"valor\":\"Joao\"");
                request.Body.Should().Contain("name=contato");
                request.Body.Should().Contain("\"nome\":\"Joao Silva\"");

                return JsonResponse(
                    "{\"sucesso\":true,\"mensagem\":\"Mensagem enviada com sucesso\",\"dados\":{\"id_mensagem\":\"message-1\",\"id_integracao\":\"100\"},\"erro\":null}");
            });

            var service = new InsideIntegrationService(new Uri(server.BaseUrl), "inside-token");

            var result = await service.SendTemplateAsync(new InsideTemplateMessageRequest
            {
                ChannelId = "channel-1",
                WhatsappId = "whatsapp-1",
                ExternalIntegrationId = "100",
                Number = "554531253000",
                TemplateName = "template_confirmacao",
                Contact = new InsideContact { Name = "Joao Silva" },
                Variables = new[]
                {
                    new InsideVariable { Key = "CLI_NAME", Value = "Joao" }
                }
            });

            await serverTask;
            result.Success.Should().BeTrue();
            result.Data.MessageId.Should().Be("message-1");
            result.Data.IntegrationId.Should().Be("100");
        }

        private static HttpResponse JsonResponse(string body)
        {
            return new HttpResponse
            {
                StatusCode = 200,
                ReasonPhrase = "OK",
                Body = body,
                ContentType = "application/json"
            };
        }

        private sealed class SingleRequestServer : IDisposable
        {
            private readonly TcpListener _listener;

            public SingleRequestServer()
            {
                _listener = new TcpListener(IPAddress.Loopback, 0);
                _listener.Start();
                var port = ((IPEndPoint)_listener.LocalEndpoint).Port;
                BaseUrl = $"http://127.0.0.1:{port}/";
            }

            public string BaseUrl { get; }

            public async Task HandleOnceAsync(Func<CapturedHttpRequest, HttpResponse> handler)
            {
                using var client = await _listener.AcceptTcpClientAsync();
                using var stream = client.GetStream();
                var request = await ReadRequestAsync(stream);
                HttpResponse response;
                try
                {
                    response = handler(request);
                }
                catch (Exception ex)
                {
                    response = new HttpResponse
                    {
                        StatusCode = 500,
                        ReasonPhrase = "Assertion Failed",
                        Body = "{\"sucesso\":false,\"mensagem\":\"" + EscapeJson(ex.Message) + "\",\"dados\":null,\"erro\":\"ASSERTION_FAILED\"}",
                        ContentType = "application/json"
                    };
                }
                await WriteResponseAsync(stream, response);
            }

            public void Dispose()
            {
                _listener.Stop();
            }

            private static async Task<CapturedHttpRequest> ReadRequestAsync(NetworkStream stream)
            {
                var buffer = new byte[8192];
                using var memory = new MemoryStream();
                int headerEnd = -1;

                while (headerEnd < 0)
                {
                    var read = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (read == 0)
                        break;

                    memory.Write(buffer, 0, read);
                    headerEnd = IndexOf(memory.ToArray(), Encoding.ASCII.GetBytes("\r\n\r\n"));
                }

                var bytes = memory.ToArray();
                var headerText = Encoding.ASCII.GetString(bytes, 0, headerEnd);
                var lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.None);
                var requestLine = lines[0].Split(' ');
                var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                for (var i = 1; i < lines.Length; i++)
                {
                    var separator = lines[i].IndexOf(':');
                    if (separator <= 0)
                        continue;

                    headers[lines[i].Substring(0, separator)] = lines[i].Substring(separator + 1).Trim();
                }

                var bodyStart = headerEnd + 4;
                var contentLength = headers.TryGetValue("Content-Length", out var lengthValue)
                    ? int.Parse(lengthValue)
                    : 0;
                var remaining = contentLength - (bytes.Length - bodyStart);

                while (remaining > 0)
                {
                    var read = await stream.ReadAsync(buffer, 0, Math.Min(buffer.Length, remaining));
                    if (read == 0)
                        break;

                    memory.Write(buffer, 0, read);
                    remaining -= read;
                }

                bytes = memory.ToArray();
                var body = contentLength > 0
                    ? Encoding.UTF8.GetString(bytes, bodyStart, contentLength)
                    : string.Empty;

                return new CapturedHttpRequest
                {
                    Method = requestLine[0],
                    Path = requestLine[1],
                    Headers = headers,
                    Body = body
                };
            }

            private static async Task WriteResponseAsync(NetworkStream stream, HttpResponse response)
            {
                var bodyBytes = Encoding.UTF8.GetBytes(response.Body ?? string.Empty);
                var header =
                    $"HTTP/1.1 {response.StatusCode} {response.ReasonPhrase}\r\n" +
                    $"Content-Type: {response.ContentType}\r\n" +
                    $"Content-Length: {bodyBytes.Length}\r\n" +
                    "Connection: close\r\n\r\n";
                var headerBytes = Encoding.ASCII.GetBytes(header);
                await stream.WriteAsync(headerBytes, 0, headerBytes.Length);
                await stream.WriteAsync(bodyBytes, 0, bodyBytes.Length);
            }

            private static int IndexOf(byte[] source, byte[] pattern)
            {
                for (var i = 0; i <= source.Length - pattern.Length; i++)
                {
                    var found = true;
                    for (var j = 0; j < pattern.Length; j++)
                    {
                        if (source[i + j] != pattern[j])
                        {
                            found = false;
                            break;
                        }
                    }

                    if (found)
                        return i;
                }

                return -1;
            }

            private static string EscapeJson(string value)
            {
                return value
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");
            }
        }

        private sealed class CapturedHttpRequest
        {
            public string Method { get; set; } = string.Empty;
            public string Path { get; set; } = string.Empty;
            public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
            public string Body { get; set; } = string.Empty;
        }

        private sealed class HttpResponse
        {
            public int StatusCode { get; set; }
            public string ReasonPhrase { get; set; } = string.Empty;
            public string Body { get; set; } = string.Empty;
            public string ContentType { get; set; } = string.Empty;
        }
    }
}
