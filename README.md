# Naty.Core

[![NuGet](https://img.shields.io/nuget/v/Naty.Core.svg)](https://www.nuget.org/packages/Naty.Core)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Naty.Core.svg)](https://www.nuget.org/packages/Naty.Core)
[![.NET Standard](https://img.shields.io/badge/.NET%20Standard-2.0-blue.svg)](https://docs.microsoft.com/en-us/dotnet/standard/net-standard)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Official .NET SDK for the **[Naty](https://github.com/Naty-App/naty-dotnet)** platform — a multi-channel corporate messaging system built on WhatsApp.

`Naty.Core` provides a strongly-typed, async-first HTTP client that wraps the Naty REST API (V2 and V3) with built-in retry logic, rate-limit handling, and transparent error mapping.

---

## Table of Contents

- [Naty.Core](#natycore)
  - [Table of Contents](#table-of-contents)
  - [Installation](#installation)
  - [Quick Start](#quick-start)
    - [Send a Message](#send-a-message)
    - [Create and Start a Campaign](#create-and-start-a-campaign)
    - [Access V3 Services](#access-v3-services)
  - [Configuration](#configuration)
    - [Constructor Overloads](#constructor-overloads)
  - [API Reference](#api-reference)
    - [V2 Services](#v2-services)
    - [V3 Services](#v3-services)
  - [Exception Handling](#exception-handling)
  - [Logging](#logging)
  - [License](#license)

---

## Installation

```bash
dotnet add package Naty.Core
```

Or via the NuGet Package Manager:

```
Install-Package Naty.Core
```

**Requirements:** .NET Standard 2.0 compatible runtime (.NET 6+, .NET Framework 4.6.1+, .NET Core 2.0+).

---

## Quick Start

### Send a Message

```csharp
using Naty.Core;
using Naty.Core.Enums;
using Naty.Core.Models;

var settings = new NatySettings
{
    BaseUrl = "https://api.portal.naty.app",
    JwtToken = "your-jwt-token-here"
};

// Use ApiVersion.V2 or ApiVersion.V3
var client = new NatyClient(ApiVersion.V3, settings);

// Send a single WhatsApp message
var response = await client.MessageService.SendAsync(new MessageRequest
{
    WhatsappId = Guid.Parse("your-whatsapp-id"),
    Number     = "5511999999999",
    Text       = "Hello from Naty.Core!"
});

Console.WriteLine($"Message ID: {response.MessageId}");
```

### Create and Start a Campaign

```csharp
var campaign = await client.CampaignService.CreateAsync(new CampaignRequest
{
    Name       = "My First Campaign",
    WhatsappId = Guid.Parse("your-whatsapp-id"),
    Messages   = new List<MessageRequestItem>
    {
        new MessageRequestItem { Number = "5511999999999", Text = "Hi there!" },
        new MessageRequestItem { Number = "5511888888888", Text = "Hi there!" }
    }
});

await client.CampaignService.StartAsync(campaign.Id);
```

### Access V3 Services

```csharp
// List open tickets
var tickets = await client.V3.Tickets.ListAsync(new TicketFilter
{
    Status = TicketStatus.Open,
    Page   = 1,
    Limit  = 20
});

foreach (var ticket in tickets.Data)
    Console.WriteLine($"[{ticket.Id}] {ticket.Subject}");

// Trigger a ChatFlow
await client.V3.ChatFlow.TriggerAsync(
    chatFlowId:  Guid.Parse("chatflow-guid"),
    whatsappId:  Guid.Parse("whatsapp-guid"),
    number:      "5511999999999"
);
```

---

## Configuration

Instantiate `NatySettings` and pass it to the `NatyClient` constructor.

| Property | Type | Default | Description |
|---|---|---|---|
| `BaseUrl` | `string` | — | **Required.** Absolute URL of the Naty API (e.g. `https://api.naty.app`). |
| `JwtToken` | `string` | — | **Required.** Bearer token for API authentication. |
| `Retry` | `int` | `1` | Retry attempts. V2: on `SlowDown` responses. V3: on HTTP 429, waiting for the server's `X-Rate-Limit-Retry-After` (up to 60 s; longer waits throw immediately). Uploads are never retried. |
| `MinMsgInterval` | `int` (ms) | `3000` | Minimum random delay between messages in a bulk send (milliseconds). |
| `MaxMsgInterval` | `int` (ms) | `9000` | Maximum random delay between messages in a bulk send (milliseconds). Must be greater than `MinMsgInterval`. |

> Settings are validated at construction time. Invalid values (e.g. bad URL, missing token, `MinMsgInterval >= MaxMsgInterval`) throw immediately with a descriptive message.

### Constructor Overloads

```csharp
// Without logging
var client = new NatyClient(ApiVersion.V3, settings);

// With Microsoft.Extensions.Logging
ILoggerFactory loggerFactory = LoggerFactory.Create(b => b.AddConsole());
var client = new NatyClient(ApiVersion.V3, settings, loggerFactory);
```

---

## API Reference

### V2 Services

Accessed via the top-level `INatyClient` properties.

| Property | Interface | Key Methods |
|---|---|---|
| `client.MessageService` | `IMessageService` | `SendAsync`, `BulkSendAsync` |
| `client.CampaignService` | `ICampaignService` | `CreateAsync`, `CreateInstantlyAsync`, `GetSummaryAsync`, `StartAsync`, `SuspendAsync`, `DeleteAsync` |
| `client.ChannelService` | `IChannelService` | `ListAsync` |
| `client.QueueService` | `IQueueService` | `ListAsync` |
| `client.UserService` | `IUserService` | `ListAsync` |
| `client.WhatsappService` | `IWhatsappService` | `ListAsync`, `StartConnectionAsync` |
| `client.LangchainConfigService` | `ILangchainConfigService` | `GetAsync`, `UpdateAsync` (AI config, `/api/v2/config`) |

Every method has an overload that accepts `IRequestOptions` for per-call customization (e.g. custom timeout or headers).

### V3 Services

Accessed via `client.V3.*`.

| Property | Interface | Key Methods |
|---|---|---|
| `client.V3.Messages` | `IMessageServiceV3` | `SendAsync`, `GetAsync` |
| `client.V3.Campaigns` | `ICampaignServiceV3` | `ListAsync`, `GetAsync`, `CreateAsync`, `CreateInstantAsync`, `SuspendAsync`, `ResumeAsync`, `DeleteAsync` |
| `client.V3.Tickets` | `ITicketService` | `ListAsync`, `GetAsync`, `CreateAsync`, `PatchAsync`, `ListMessagesAsync` |
| `client.V3.Contacts` | `IContactService` | `ListAsync`, `GetAsync`, `CreateAsync`, `UpdateAsync`, `PatchAsync`, `DeleteAsync`, `BlockAsync`, `UnblockAsync`, `ArchiveAsync`, `UnarchiveAsync`, `ListAttachmentsAsync`, `UploadAttachmentsAsync`, `DeleteAttachmentAsync` |
| `client.V3.ContactCustomFields` | `IContactCustomFieldService` | Groups and definitions: `List`, `Create`, `Update`, `Reorder`, `Delete` |
| `client.V3.Connections` | `IConnectionService` | `ListAsync`, `GetAsync`, `RestartAsync` |
| `client.V3.Channels` | `IChannelServiceV3` | `ListAsync`, `GetAsync` |
| `client.V3.Queues` | `IQueueServiceV3` | `ListAsync`, `GetAsync` |
| `client.V3.Users` | `IUserServiceV3` | `ListAsync`, `GetAsync`, `ActivateAsync`, `DeactivateAsync`, `DeleteAsync` |
| `client.V3.Tags` | `ITagService` | `ListAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync` |
| `client.V3.Medias` | `IMediaService` | `UploadAsync`, `GetAsync`, `DeleteAsync` |
| `client.V3.MetaTemplates` | `IMetaTemplateService` | `ListAsync`, `GetAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync` |
| `client.V3.Webhooks` | `IWebhookService` | `ListAsync`, `GetAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `TestAsync` |
| `client.V3.ChatFlow` | `IChatFlowService` | `TriggerAsync` |
| `client.V3.Usage` | `IUsageService` | `GetAsync` |
| `client.V3.GetHealthAsync()` | `INatyClientV3` | Checks API reachability and token (`GET /api/v3`) |

### Inside Integration

Accessed via `client.Inside`.

| Method | Backend endpoint |
|---|---|
| `ListTemplatesAsync` | `POST /webhook/consultar-templates` |
| `SendTemplateAsync` | `POST /webhook/enviarmensagem` |
| `SendMessageAsync` | `POST /webhook/mensagens` |

The Inside integration uses the external integration bearer token and sends requests as `multipart/form-data`.

---

## Cancellation & HttpClient

Every V2 and V3 method accepts an optional `CancellationToken` (cancelling also aborts a pending rate-limit retry wait):

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var contacts = await client.V3.Contacts.ListAsync(new ContactFilter { Search = "Ana" }, cts.Token);
```

To integrate with `IHttpClientFactory`, pass your own `HttpClient`. `BaseAddress` and the `Authorization` header are taken from the settings only when absent, and the SDK never disposes the client:

```csharp
var client = new NatyClient(ApiVersion.V3, settings, httpClientFactory.CreateClient("naty"));
```

> The Inside integration (`client.Inside`) does not take a `CancellationToken` yet.

## Exception Handling

| Exception | When thrown |
|---|---|
| `MaxRequestPerHourException` | API rate limit exceeded. Contains `Limit`, `Remaining`, `Reset` (UTC `DateTime`) and `RetryAfter` (V3). |
| `NatyApiV3Exception` | V3 API returned an error response. Contains `StatusCode`, `RequestId`, and `ApiMessage`. |

```csharp
try
{
    await client.MessageService.SendAsync(request);
}
catch (MaxRequestPerHourException ex)
{
    Console.WriteLine($"Rate limit hit. Resets at {ex.Reset:u}. Limit: {ex.Limit}");
}
catch (NatyApiV3Exception ex)
{
    Console.WriteLine($"API error [{ex.StatusCode}] {ex.ApiMessage} (requestId: {ex.RequestId})");
}
```

Error code constants are available in `ErrorCodes`:

```csharp
// ErrorCodes.ERR_MAX_REQUEST_PER_HOUR
// ErrorCodes.ERR_SLOW_DOWN
```

---

## Logging

Pass an `ILoggerFactory` to enable structured logging inside the SDK:

```csharp
using Microsoft.Extensions.Logging;

var loggerFactory = LoggerFactory.Create(builder =>
    builder.AddConsole().SetMinimumLevel(LogLevel.Debug));

var client = new NatyClient(ApiVersion.V3, settings, loggerFactory);
```

The SDK logs HTTP requests, retries, and rate-limit events at `Debug` / `Warning` levels.

---

## License

This project is licensed under the [MIT License](LICENSE).

© 2026 NatyApp
