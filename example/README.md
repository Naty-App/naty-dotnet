# Naty.Example.Cli

An interactive console application for exploring and testing the **Naty.Core** SDK. It provides a hierarchical menu that covers every available API operation — messages, campaigns, contacts, tickets, webhooks, and more — without writing a single line of code.

---

## Table of Contents

- [Naty.Example.Cli](#natyexamplecli)
  - [Table of Contents](#table-of-contents)
  - [Prerequisites](#prerequisites)
  - [Configuration](#configuration)
    - [Required fields](#required-fields)
    - [TestDefaults (optional)](#testdefaults-optional)
    - [Logging](#logging)
  - [Running](#running)
  - [Available Operations](#available-operations)
  - [Step-by-Step Walkthroughs](#step-by-step-walkthroughs)
    - [1 — Discover your IDs (first run)](#1--discover-your-ids-first-run)
    - [2 — Send your first message](#2--send-your-first-message)
    - [3 — Create and start a campaign](#3--create-and-start-a-campaign)
    - [4 — Test error handling](#4--test-error-handling)
  - [Tips](#tips)

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) installed
- A running Naty API instance (cloud or self-hosted)
- A valid **JWT token** obtained from your Naty account

---

## Configuration

All settings live in `appsettings.json` in this directory. Open the file and fill in the required values before running.

```json
{
  "NatySettings": {
    "BaseUrl": "https://api.portal.naty.app",
    "JwtToken": "<your-jwt-token>",
    "Retry": 1,
    "MinMsgInterval": 3000,
    "MaxMsgInterval": 9000
  },
  "TestDefaults": {
    "WhatsappId": "<whatsapp-connection-guid>",
    "QueueId": "<queue-guid>",
    "ChannelId": "<channel-guid>",
    "UserId": "<user-guid>",
    "TestPhoneNumber": "5511999999999"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "System": "Warning",
      "Naty": "Debug"
    }
  }
}
```

### Required fields

| Field | Description |
|---|---|
| `NatySettings.BaseUrl` | Base URL of the Naty API (e.g. `https://api.portal.naty.app`). |
| `NatySettings.JwtToken` | Bearer token for authentication. Find it in your Naty dashboard under **Settings → API Token**. |

### TestDefaults (optional)

These values pre-fill prompts so you don't have to type GUIDs on every run. They can always be overridden interactively.

| Field | How to find it |
|---|---|
| `WhatsappId` | Run the app → **WhatsApp Operations → List WhatsApps** — the ID is shown in the result table. |
| `QueueId` | Run the app → **Queue Operations → List Queues**. |
| `ChannelId` | Run the app → **Channel Operations → List Channels**. |
| `UserId` | Run the app → **User Operations → List Users**. |
| `TestPhoneNumber` | Any valid WhatsApp number in E.164 format (e.g. `5511999999999`). |

> **Tip:** Run the app once with an empty `TestDefaults` block to discover all IDs from the API, then paste them back into `appsettings.json`.

### Logging

The `Naty` namespace is set to `Debug` by default, which shows every HTTP request the SDK makes. Change it to `Information` or `Warning` to reduce noise once you're comfortable.

---

## Running

```bash
# From the solution root
cd naty-dotnet/Example
dotnet run
```

Or build first for a faster startup on repeated runs:

```bash
dotnet build
dotnet run --no-build
```

You should see the main menu:

```
╔══════════════════════════════════╗
║       Naty.Core Test Console     ║
╚══════════════════════════════════╝

 [1] Campaign Operations
 [2] Message Operations
 [3] WhatsApp Operations
 [4] Queue Operations
 [5] Channel Operations
 [6] User Operations
 [0] Exit
```

---

## Smoke test against a real environment (non-interactive)

Use this to validate the SDK's contract (models, pagination, error format, cancellation) against a **homologation** environment. Keep the token out of the repo:

```powershell
$env:NATY_NatySettings__BaseUrl  = "https://<your-homologation-host>"
$env:NATY_NatySettings__JwtToken = "<token>"      # or put it in appsettings.local.json (git-ignored)

dotnet run -- --smoke                    # READ-ONLY: ~30 checks, nothing is changed
dotnet run -- --smoke --write            # + scenario that creates and then deletes its own data
dotnet run -- --smoke --write --yes      # same, without the confirmation prompt (CI)
dotnet run -- --smoke --timeout 300      # overall timeout in seconds (default 180); Ctrl+C also cancels
```

| Mode | What it does |
|---|---|
| `--smoke` | Health, usage, list + get for connections, channels, queues, users, tags, contacts, tickets, campaigns, templates, webhooks; contact attachments, custom fields, ticket messages and message detail; V2 lists and AI config; and a cancelled-token check |
| `--write` | Creates a tag, a custom-field group and definition, and a contact (named `sdk-smoke-<timestamp>`); patches it, blocks/unblocks, archives/unarchives, uploads/lists/deletes an attachment; then removes everything. **It never sends messages or campaigns.** |

Every check prints `PASS`, `FAIL` or `SKIP` (empty list, or a token without the required scope). A `FAIL` shows either the contract violation found (for example *"nested 'contact' missing"*) or the API error (`HTTP 400 VALIDATION_ERROR: ... [field: message] (requestId ...)`) so it can be matched with the backend logs. Exit code: `0` all passed, `1` at least one failure, `2` not run (missing token or confirmation).

Operations added to the interactive menu: users (activate / deactivate / delete), contacts (block, unblock, archive, unarchive, attachments, custom fields), message detail, Meta templates, health check, and V2 AI configuration.

## Available Operations

| Menu | Option | Description |
|---|---|---|
| **Campaign** | 1 | Create a scheduled campaign |
| | 2 | Create an instant campaign |
| | 3 | Get campaign summary |
| | 4 | Start a campaign |
| | 5 | Suspend a campaign |
| | 6 | Delete a campaign |
| **Message** | 1 | Send a single message |
| | 2 | Bulk send messages |
| **WhatsApp** | 1 | List all WhatsApp connections |
| | 2 | Start a WhatsApp connection |
| **Queue** | 1 | List queues (with assigned users) |
| **Channel** | 1 | List channels (with connections) |
| **User** | 1 | List users |

---

## Step-by-Step Walkthroughs

### 1 — Discover your IDs (first run)

Before testing any write operation, you need the GUIDs for your WhatsApp connection, queues, and channels.

1. Start the app: `dotnet run`
2. Select `3` → **WhatsApp Operations** → `1` **List WhatsApps**
   - Copy the `Id` of an active connection and paste it into `TestDefaults.WhatsappId`.
3. Select `4` → **Queue Operations** → `1` **List Queues**
   - Copy a queue `Id` into `TestDefaults.QueueId`.
4. Select `5` → **Channel Operations** → `1` **List Channels**
   - Copy a channel `Id` into `TestDefaults.ChannelId`.
5. Set `TestDefaults.TestPhoneNumber` to a real number you own (to receive the test messages).

### 2 — Send your first message

1. Select `2` → **Message Operations** → `1` **Send Message**
2. Confirm or override the WhatsApp ID (press Enter to use the default).
3. Enter the destination phone number.
4. Choose message type: `text`, `image`, `audio`, or `document`.
5. Type the message text (or paste a media URL).
6. Confirm — the SDK sends the request and prints the response with the message ID.

### 3 — Create and start a campaign

1. Select `1` → **Campaign Operations** → `1` **Create Campaign**
2. Enter a campaign name.
3. Confirm the WhatsApp ID.
4. Add contacts interactively: enter a phone number and message text, then repeat. Type `done` to finish.
5. Optionally assign a queue, channel, or schedule date.
6. Note the **Campaign ID** printed in the response.
7. Back in the Campaign menu, select `4` **Start Campaign**, enter the campaign ID → the campaign starts.

### 4 — Test error handling

To verify how the SDK surfaces errors, try deliberately sending to an invalid number or using a wrong campaign ID. The app prints the exception type and message, letting you see `MaxRequestPerHourException` and `NatyApiV3Exception` in action.

---

## Tips

- **All `TestDefaults` fields are optional** — the app always prompts for any missing value at runtime.
- **Destructive operations** (Delete, Suspend) ask for confirmation before executing.
- **Debug-level logs** show the raw HTTP status code and retry attempts, useful when diagnosing connectivity issues.
- **Multi-type messages** (image, audio, document) require a publicly accessible URL for the media file.
