using Microsoft.Extensions.Logging;
using Naty.Core;
using Naty.Core.Interfaces;
using Naty.Core.Models;
using Naty.Core.Models.V3;

namespace Naty.Example.Cli
{
    public partial class MenuManager
    {
        private readonly INatyClient _natyClient;
        private readonly TestDataBuilder _dataBuilder;
        private readonly ILogger<MenuManager> _logger;

        public MenuManager(INatyClient natyClient, TestDataBuilder dataBuilder, ILogger<MenuManager> logger)
        {
            _natyClient = natyClient;
            _dataBuilder = dataBuilder;
            _logger = logger;
        }

        public async Task RunAsync()
        {
            ConsoleKey key;
            do
            {
                ShowMainMenu();
                key = Console.ReadKey(true).Key;

                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1:
                            await ShowCampaignMenuAsync();
                            break;

                        case ConsoleKey.D2 or ConsoleKey.NumPad2:
                            await ShowMessageMenuAsync();
                            break;

                        case ConsoleKey.D3 or ConsoleKey.NumPad3:
                            await ShowWhatsAppMenuAsync();
                            break;

                        case ConsoleKey.D4 or ConsoleKey.NumPad4:
                            await ShowQueueMenuAsync();
                            break;

                        case ConsoleKey.D5 or ConsoleKey.NumPad5:
                            await ShowChannelMenuAsync();
                            break;

                        case ConsoleKey.D6 or ConsoleKey.NumPad6:
                            await ShowUserMenuAsync();
                            break;

                        case ConsoleKey.D7 or ConsoleKey.NumPad7:
                            await ShowV3MenuAsync();
                            break;

                        case ConsoleKey.D8 or ConsoleKey.NumPad8:
                            await ShowLangchainConfigMenuAsync();
                            break;

                        case ConsoleKey.Escape:
                            ConsoleHelper.WriteSuccess("Exiting the application. Goodbye!");
                            break;

                        default:
                            ConsoleHelper.WriteError("Invalid option. Please select a valid option.");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (OperationCanceledException)
                {
                    ConsoleHelper.WriteWarning("Operation cancelled by user");
                    ConsoleHelper.WaitForKey();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error executing menu option");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }

            } while (key != ConsoleKey.Escape);
        }

        private void ShowMainMenu()
        {
            ConsoleHelper.ShowAppHeader();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("═══ Main Menu ═══");
            Console.WriteLine();
            Console.WriteLine("  1. Campaign Operations");
            Console.WriteLine("  2. Message Operations");
            Console.WriteLine("  3. WhatsApp Operations");
            Console.WriteLine("  4. Queue Operations");
            Console.WriteLine("  5. Channel Operations");
            Console.WriteLine("  6. User Operations");
            Console.WriteLine("  7. API V3 Operations");
            Console.WriteLine("  8. AI configuration (V2 Langchain)");
            Console.WriteLine();
            Console.WriteLine("  ESC. Exit");
            Console.WriteLine();
            Console.ResetColor();
            Console.Write("Select an option: ");
        }

        #region Campaign Menu

        private async Task ShowCampaignMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ShowCampaignSubMenu();
                key = Console.ReadKey(true).Key;

                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1:
                            await CreateCampaignAsync();
                            break;

                        case ConsoleKey.D2 or ConsoleKey.NumPad2:
                            await CreateCampaignInstantlyAsync();
                            break;

                        case ConsoleKey.D3 or ConsoleKey.NumPad3:
                            await GetCampaignSummaryAsync();
                            break;

                        case ConsoleKey.D4 or ConsoleKey.NumPad4:
                            await StartCampaignAsync();
                            break;

                        case ConsoleKey.D5 or ConsoleKey.NumPad5:
                            await SuspendCampaignAsync();
                            break;

                        case ConsoleKey.D6 or ConsoleKey.NumPad6:
                            await DeleteCampaignAsync();
                            break;

                        case ConsoleKey.Escape:
                            return;

                        default:
                            ConsoleHelper.WriteError("Invalid option");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in campaign operation");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }

            } while (true);
        }

        private void ShowCampaignSubMenu()
        {
            ConsoleHelper.WriteHeader("Campaign Operations");
            Console.WriteLine("  1. Create Campaign (Scheduled)");
            Console.WriteLine("  2. Create Campaign Instantly");
            Console.WriteLine("  3. Get Campaign Summary");
            Console.WriteLine("  4. Start Campaign");
            Console.WriteLine("  5. Suspend Campaign");
            Console.WriteLine("  6. Delete Campaign");
            Console.WriteLine();
            Console.WriteLine("  ESC. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select an option: ");
        }

        private async Task CreateCampaignAsync()
        {
            ConsoleHelper.WriteHeader("Create Campaign (Scheduled)");

            var request = _dataBuilder.BuildCampaignRequest();
            var options = _dataBuilder.BuildCampaignOptions();

            _logger.LogInformation("Creating campaign: {CampaignName}", request.Name);

            var result = await _natyClient.CampaignService.CreateAsync(request, options);

            ConsoleHelper.WriteSuccess("Campaign created successfully!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);

            ConsoleHelper.WaitForKey();
        }

        private async Task CreateCampaignInstantlyAsync()
        {
            ConsoleHelper.WriteHeader("Create Campaign Instantly");

            var request = _dataBuilder.BuildCampaignRequest();
            var options = _dataBuilder.BuildCampaignOptions();

            _logger.LogInformation("Creating instant campaign: {CampaignName}", request.Name);

            var result = await _natyClient.CampaignService.CreateInstantlyAsync(request, options);

            ConsoleHelper.WriteSuccess("Instant campaign created and started!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);

            ConsoleHelper.WaitForKey();
        }

        private async Task GetCampaignSummaryAsync()
        {
            ConsoleHelper.WriteHeader("Get Campaign Summary");

            var campaignId = _dataBuilder.GetCampaignId();

            _logger.LogInformation("Fetching summary for campaign: {CampaignId}", campaignId);

            var result = await _natyClient.CampaignService.GetSummaryAsync(campaignId);

            ConsoleHelper.WriteSuccess("Campaign summary retrieved!");
            ConsoleHelper.WriteSeparator();

            foreach (var summary in result)
            {
                Console.WriteLine($"Campaign: {summary.Name} (ID: {summary.CampaignId})");
                Console.WriteLine();
                ConsoleHelper.WriteTable(
                    new[]
                    {
                        ("Metric", "Value"),
                        ("Scheduled", summary.Summary?.Scheduled.ToString() ?? "0"),
                        ("Pending", summary.Summary?.Pending.ToString() ?? "0"),
                        ("Sent", summary.Summary?.Sent.ToString() ?? "0"),
                        ("Received", summary.Summary?.Received.ToString() ?? "0"),
                        ("Read", summary.Summary?.Read.ToString() ?? "0"),
                        ("Invalid Number", summary.Summary?.InvalidNumber.ToString() ?? "0")
                    },
                    ("Metric", t => t.Item1),
                    ("Value", t => t.Item2)
                );
            }

            ConsoleHelper.WaitForKey();
        }

        private async Task StartCampaignAsync()
        {
            ConsoleHelper.WriteHeader("Start Campaign");

            var campaignId = _dataBuilder.GetCampaignId();

            if (!InputHelper.ReadYesNo($"Start campaign {campaignId}?", true))
            {
                ConsoleHelper.WriteWarning("Operation cancelled");
                ConsoleHelper.WaitForKey();
                return;
            }

            _logger.LogInformation("Starting campaign: {CampaignId}", campaignId);

            var result = await _natyClient.CampaignService.StartAsync(campaignId);

            ConsoleHelper.WriteSuccess("Campaign started!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);

            ConsoleHelper.WaitForKey();
        }

        private async Task SuspendCampaignAsync()
        {
            ConsoleHelper.WriteHeader("Suspend Campaign");

            var campaignId = _dataBuilder.GetCampaignId();

            if (!InputHelper.ReadYesNo($"Suspend campaign {campaignId}?", true))
            {
                ConsoleHelper.WriteWarning("Operation cancelled");
                ConsoleHelper.WaitForKey();
                return;
            }

            _logger.LogInformation("Suspending campaign: {CampaignId}", campaignId);

            var result = await _natyClient.CampaignService.SuspendAsync(campaignId);

            ConsoleHelper.WriteSuccess("Campaign suspended!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);

            ConsoleHelper.WaitForKey();
        }

        private async Task DeleteCampaignAsync()
        {
            ConsoleHelper.WriteHeader("Delete Campaign");

            var campaignId = _dataBuilder.GetCampaignId();

            ConsoleHelper.WriteWarning("This operation cannot be undone!");
            if (!InputHelper.ReadYesNo($"Delete campaign {campaignId}?", false))
            {
                ConsoleHelper.WriteWarning("Operation cancelled");
                ConsoleHelper.WaitForKey();
                return;
            }

            _logger.LogInformation("Deleting campaign: {CampaignId}", campaignId);

            var result = await _natyClient.CampaignService.DeleteAsync(campaignId);

            ConsoleHelper.WriteSuccess("Campaign deleted!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);

            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region Message Menu

        private async Task ShowMessageMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ShowMessageSubMenu();
                key = Console.ReadKey(true).Key;

                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1:
                            await SendMessageAsync();
                            break;

                        case ConsoleKey.D2 or ConsoleKey.NumPad2:
                            await BulkSendMessageAsync();
                            break;

                        case ConsoleKey.Escape:
                            return;

                        default:
                            ConsoleHelper.WriteError("Invalid option");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in message operation");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }

            } while (true);
        }

        private void ShowMessageSubMenu()
        {
            ConsoleHelper.WriteHeader("Message Operations");
            Console.WriteLine("  1. Send Message");
            Console.WriteLine("  2. Bulk Send Messages");
            Console.WriteLine();
            Console.WriteLine("  ESC. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select an option: ");
        }

        private async Task SendMessageAsync()
        {
            ConsoleHelper.WriteHeader("Send Message");

            var request = _dataBuilder.BuildMessageRequest();

            _logger.LogInformation("Sending {Count} message(s)", request.Messages.Count);

            var result = await _natyClient.MessageService.SendAsync(request);

            ConsoleHelper.WriteSuccess($"Sent {request.Messages.Count} message(s)!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);

            ConsoleHelper.WaitForKey();
        }

        private async Task BulkSendMessageAsync()
        {
            ConsoleHelper.WriteHeader("Bulk Send Messages");

            var batchCount = InputHelper.ReadInt("How many batches?", min: 1, max: 10);
            var requests = new List<MessageRequest>();

            for (int i = 0; i < batchCount; i++)
            {
                Console.WriteLine();
                ConsoleHelper.WriteInfo($"Batch {i + 1} of {batchCount}");
                requests.Add(_dataBuilder.BuildMessageRequest());
            }

            _logger.LogInformation("Bulk sending {BatchCount} batches", batchCount);

            var results = await _natyClient.MessageService.BulkSendAsync(requests);

            ConsoleHelper.WriteSuccess($"Bulk send completed!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(results);

            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region WhatsApp Menu

        private async Task ShowWhatsAppMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ShowWhatsAppSubMenu();
                key = Console.ReadKey(true).Key;

                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1:
                            await ListWhatsAppsAsync();
                            break;

                        case ConsoleKey.D2 or ConsoleKey.NumPad2:
                            await StartWhatsAppConnectionAsync();
                            break;

                        case ConsoleKey.Escape:
                            return;

                        default:
                            ConsoleHelper.WriteError("Invalid option");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in WhatsApp operation");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }

            } while (true);
        }

        private void ShowWhatsAppSubMenu()
        {
            ConsoleHelper.WriteHeader("WhatsApp Operations");
            Console.WriteLine("  1. List WhatsApps");
            Console.WriteLine("  2. Start WhatsApp Connection");
            Console.WriteLine();
            Console.WriteLine("  ESC. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select an option: ");
        }

        private async Task ListWhatsAppsAsync()
        {
            ConsoleHelper.WriteHeader("List of WhatsApps");

            _logger.LogInformation("Fetching WhatsApp list");

            var result = await _natyClient.WhatsappService.ListAsync();
            var whatsapps = result.ToList();

            ConsoleHelper.WriteSuccess($"Found {whatsapps.Count} WhatsApp connection(s)");
            ConsoleHelper.WriteSeparator();

            if (whatsapps.Any())
            {
                ConsoleHelper.WriteTable(
                    whatsapps,
                    ("ID", w => w.Id.ToString()),
                    ("Name", w => w.Name ?? "N/A"),
                    ("Status", w => w.Status ?? "N/A"),
                    ("Channel ID", w => w.ChannelId?.ToString() ?? "N/A")
                );
            }

            ConsoleHelper.WaitForKey();
        }

        private async Task StartWhatsAppConnectionAsync()
        {
            ConsoleHelper.WriteHeader("Start WhatsApp Connection");

            var whatsappId = _dataBuilder.GetWhatsappId();

            if (!InputHelper.ReadYesNo($"Start/Restart WhatsApp connection {whatsappId}?", true))
            {
                ConsoleHelper.WriteWarning("Operation cancelled");
                ConsoleHelper.WaitForKey();
                return;
            }

            _logger.LogInformation("Starting WhatsApp connection: {WhatsappId}", whatsappId);

            var result = await _natyClient.WhatsappService.StartConnectionAsync(whatsappId);

            ConsoleHelper.WriteSuccess("Connection started!");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);

            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region Queue Menu

        private async Task ShowQueueMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ShowQueueSubMenu();
                key = Console.ReadKey(true).Key;

                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1:
                            await ListQueuesAsync();
                            break;

                        case ConsoleKey.Escape:
                            return;

                        default:
                            ConsoleHelper.WriteError("Invalid option");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in queue operation");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }

            } while (true);
        }

        private void ShowQueueSubMenu()
        {
            ConsoleHelper.WriteHeader("Queue Operations");
            Console.WriteLine("  1. List Queues");
            Console.WriteLine();
            Console.WriteLine("  ESC. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select an option: ");
        }

        private async Task ListQueuesAsync()
        {
            ConsoleHelper.WriteHeader("List of Queues");

            _logger.LogInformation("Fetching queue list");

            var result = await _natyClient.QueueService.ListAsync();
            var queues = result.ToList();

            ConsoleHelper.WriteSuccess($"Found {queues.Count} queue(s)");
            ConsoleHelper.WriteSeparator();

            if (queues.Any())
            {
                foreach (var queue in queues)
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"Queue: {queue.Name} (ID: {queue.Id})");
                    Console.ResetColor();

                    if (queue.Users?.Any() == true)
                    {
                        ConsoleHelper.WriteTable(
                            queue.Users,
                            ("User ID", u => u.Id.ToString() ?? "N/A"),
                            ("Name", u => u.Name ?? "N/A"),
                            ("Email", u => u.Email ?? "N/A")
                        );
                    }
                    else
                    {
                        ConsoleHelper.WriteWarning("  No users assigned to this queue");
                    }
                }
            }

            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region Channel Menu

        private async Task ShowChannelMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ShowChannelSubMenu();
                key = Console.ReadKey(true).Key;

                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1:
                            await ListChannelsAsync();
                            break;

                        case ConsoleKey.Escape:
                            return;

                        default:
                            ConsoleHelper.WriteError("Invalid option");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in channel operation");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }

            } while (true);
        }

        private void ShowChannelSubMenu()
        {
            ConsoleHelper.WriteHeader("Channel Operations");
            Console.WriteLine("  1. List Channels");
            Console.WriteLine();
            Console.WriteLine("  ESC. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select an option: ");
        }

        private async Task ListChannelsAsync()
        {
            ConsoleHelper.WriteHeader("List of Channels");

            _logger.LogInformation("Fetching channel list");

            var result = await _natyClient.ChannelService.ListAsync();
            var channels = result.ToList();

            ConsoleHelper.WriteSuccess($"Found {channels.Count} channel(s)");
            ConsoleHelper.WriteSeparator();

            if (channels.Any())
            {
                foreach (var channel in channels)
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"Channel: {channel.Name} (ID: {channel.Id})");
                    Console.ResetColor();

                    if (channel.Connections?.Any() == true)
                    {
                        ConsoleHelper.WriteTable(
                            channel.Connections,
                            ("Connection ID", c => c.Id.ToString()),
                            ("Name", c => c.Name ?? "N/A"),
                            ("Status", c => c.Status ?? "N/A")
                        );
                    }
                    else
                    {
                        ConsoleHelper.WriteWarning("  No connections in this channel");
                    }
                }
            }

            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region User Menu

        private async Task ShowUserMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ShowUserSubMenu();
                key = Console.ReadKey(true).Key;

                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1:
                            await ListUsersAsync();
                            break;

                        case ConsoleKey.Escape:
                            return;

                        default:
                            ConsoleHelper.WriteError("Invalid option");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in user operation");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }

            } while (true);
        }

        private void ShowUserSubMenu()
        {
            ConsoleHelper.WriteHeader("User Operations");
            Console.WriteLine("  1. List Users");
            Console.WriteLine();
            Console.WriteLine("  ESC. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select an option: ");
        }

        private async Task ListUsersAsync()
        {
            ConsoleHelper.WriteHeader("List of Users");

            _logger.LogInformation("Fetching user list");

            var result = await _natyClient.UserService.ListAsync();
            var users = result.ToList();

            ConsoleHelper.WriteSuccess($"Found {users.Count} user(s)");
            ConsoleHelper.WriteSeparator();

            if (users.Any())
            {
                ConsoleHelper.WriteTable(
                    users,
                    ("ID", u => u.Id.ToString() ?? "N/A"),
                    ("Name", u => u.Name ?? "N/A"),
                    ("Email", u => u.Email ?? "N/A")
                );
            }

            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region API V3 Menu — Main router

        private async Task ShowV3MenuAsync()
        {
            ConsoleKey key;
            do
            {
                ShowV3MainMenu();
                key = Console.ReadKey(true).Key;
                try
                {
                    switch (key)
                    {
                        case ConsoleKey.D1 or ConsoleKey.NumPad1: await ShowV3ConnectionsMenuAsync(); break;
                        case ConsoleKey.D2 or ConsoleKey.NumPad2: await ShowV3ChannelsMenuAsync(); break;
                        case ConsoleKey.D3 or ConsoleKey.NumPad3: await ShowV3QueuesMenuAsync(); break;
                        case ConsoleKey.D4 or ConsoleKey.NumPad4: await ShowV3UsersMenuAsync(); break;
                        case ConsoleKey.D5 or ConsoleKey.NumPad5: await ShowV3TagsMenuAsync(); break;
                        case ConsoleKey.D6 or ConsoleKey.NumPad6: await ShowV3ContactsMenuAsync(); break;
                        case ConsoleKey.D7 or ConsoleKey.NumPad7: await ShowV3TicketsMenuAsync(); break;
                        case ConsoleKey.D8 or ConsoleKey.NumPad8: await ShowV3MessagesMenuAsync(); break;
                        case ConsoleKey.D9 or ConsoleKey.NumPad9: await ShowV3MediasMenuAsync(); break;
                        case ConsoleKey.A: await ShowV3CampaignsMenuAsync(); break;
                        case ConsoleKey.B: await ShowV3WebhooksMenuAsync(); break;
                        case ConsoleKey.C: await ShowV3ChatFlowMenuAsync(); break;
                        case ConsoleKey.D: await V3GetUsageAsync(); break;
                        case ConsoleKey.E: await ShowV3MetaTemplatesMenuAsync(); break;
                        case ConsoleKey.F: await V3HealthAsync(); break;
                        case ConsoleKey.Escape: return;
                        default:
                            ConsoleHelper.WriteError("Invalid option");
                            ConsoleHelper.WaitForKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in V3 operation");
                    ConsoleHelper.WriteError($"Error: {ex.Message}");
                    ConsoleHelper.WaitForKey();
                }
            } while (true);
        }

        private static void ShowV3MainMenu()
        {
            ConsoleHelper.WriteHeader("API V3 — Select Service");
            Console.WriteLine("  1. Connections");
            Console.WriteLine("  2. Channels");
            Console.WriteLine("  3. Queues");
            Console.WriteLine("  4. Users");
            Console.WriteLine("  5. Tags");
            Console.WriteLine("  6. Contacts");
            Console.WriteLine("  7. Tickets");
            Console.WriteLine("  8. Messages");
            Console.WriteLine("  9. Medias");
            Console.WriteLine("  A. Campaigns");
            Console.WriteLine("  B. Webhooks");
            Console.WriteLine("  C. ChatFlow");
            Console.WriteLine("  D. Usage");
            Console.WriteLine("  E. Meta templates");
            Console.WriteLine("  F. Health check");
            Console.WriteLine();
            Console.WriteLine("  ESC. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Select a service: ");
        }

        #endregion

        #region V3 — Connections

        private async Task ShowV3ConnectionsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Connections");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine("  3. Restart");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListConnectionsAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetConnectionAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3RestartConnectionAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListConnectionsAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Connections › List");
            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
            var status = InputHelper.ReadString("Status filter (CONNECTED/DISCONNECTED/OPENING, blank for all)", required: false);
            var filter = new ConnectionFilter
            {
                Page = page, Limit = limit,
                Status = string.IsNullOrWhiteSpace(status) ? null : status
            };
            var result = await _natyClient.V3.Connections.ListAsync(filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetConnectionAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Connections › Get");
            var id = InputHelper.ReadGuid("Connection ID");
            var result = await _natyClient.V3.Connections.GetAsync(id);
            ConsoleHelper.WriteSuccess($"{result.Name} — {result.Status}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3RestartConnectionAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Connections › Restart");
            var id = InputHelper.ReadGuid("Connection ID");
            if (!InputHelper.ReadYesNo($"Restart connection {id}?", false)) { ConsoleHelper.WaitForKey(); return; }
            await _natyClient.V3.Connections.RestartAsync(id);
            ConsoleHelper.WriteSuccess("Restart requested.");
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Channels

        private async Task ShowV3ChannelsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Channels");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListChannelsAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetChannelAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListChannelsAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Channels › List");
            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
            var result = await _natyClient.V3.Channels.ListAsync(new PaginationRequest { Page = page, Limit = limit });
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetChannelAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Channels › Get");
            var id = InputHelper.ReadGuid("Channel ID");
            var result = await _natyClient.V3.Channels.GetAsync(id);
            ConsoleHelper.WriteSuccess(result.Name);
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Queues

        private async Task ShowV3QueuesMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Queues");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListQueuesAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetQueueAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListQueuesAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Queues › List");
            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
            var orderBy = InputHelper.ReadString("Order by (name/position, blank for default)", required: false);
            var filter = new QueueFilter
            {
                Page = page, Limit = limit,
                OrderBy = string.IsNullOrWhiteSpace(orderBy) ? null : orderBy
            };
            var result = await _natyClient.V3.Queues.ListAsync(filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetQueueAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Queues › Get");
            var id = InputHelper.ReadGuid("Queue ID");
            var result = await _natyClient.V3.Queues.GetAsync(id);
            ConsoleHelper.WriteSuccess(result.Name);
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Users

        private async Task ShowV3UsersMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Users");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine("  3. Activate");
                Console.WriteLine("  4. Deactivate");
                Console.WriteLine("  5. Delete (async)");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListUsersAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetUserAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3ActivateUserAsync(); break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4: await V3DeactivateUserAsync(); break;
                    case ConsoleKey.D5 or ConsoleKey.NumPad5: await V3DeleteUserAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListUsersAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Users › List");
            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
            var search = InputHelper.ReadString("Search (name/email, blank for all)", required: false);
            var profile = InputHelper.ReadString("Profile (admin/supervisor/user, blank for all)", required: false);
            var filter = new UserFilter
            {
                Page = page, Limit = limit,
                Search = string.IsNullOrWhiteSpace(search) ? null : search,
                Profile = string.IsNullOrWhiteSpace(profile) ? null : profile
            };
            var result = await _natyClient.V3.Users.ListAsync(filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetUserAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Users › Get");
            var id = InputHelper.ReadGuid("User ID");
            var result = await _natyClient.V3.Users.GetAsync(id);
            ConsoleHelper.WriteSuccess($"{result.Name} — {result.Email}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Tags

        private async Task ShowV3TagsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Tags");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Create");
                Console.WriteLine("  3. Update");
                Console.WriteLine("  4. Delete");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListTagsAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3CreateTagAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3UpdateTagAsync(); break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4: await V3DeleteTagAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListTagsAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tags › List");
            var origin = InputHelper.ReadString("Origin (contact/ticket/board, blank for all)", required: false);
            var search = InputHelper.ReadString("Search (blank for all)", required: false);
            var filter = new TagFilter
            {
                Page = 1, Limit = 50,
                Origin = string.IsNullOrWhiteSpace(origin) ? null : origin,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            var result = await _natyClient.V3.Tags.ListAsync(filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3CreateTagAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tags › Create");
            var name = InputHelper.ReadString("Tag name");
            var color = InputHelper.ReadString("Color (hex, e.g. #ff0000, blank to skip)", required: false);
            var origin = InputHelper.ReadString("Origin (contact/ticket/board)");
            var request = new TagRequest
            {
                Name = name,
                Color = string.IsNullOrWhiteSpace(color) ? null : color,
                Origin = origin
            };
            var result = await _natyClient.V3.Tags.CreateAsync(request);
            ConsoleHelper.WriteSuccess($"Tag created: {result.Id}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3UpdateTagAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tags › Update");
            var id = InputHelper.ReadGuid("Tag ID");
            var name = InputHelper.ReadString("New name");
            var color = InputHelper.ReadString("Color (blank to skip)", required: false);
            var origin = InputHelper.ReadString("Origin (contact/ticket/board)");
            var request = new TagRequest
            {
                Name = name,
                Color = string.IsNullOrWhiteSpace(color) ? null : color,
                Origin = origin
            };
            var result = await _natyClient.V3.Tags.UpdateAsync(id, request);
            ConsoleHelper.WriteSuccess("Tag updated.");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3DeleteTagAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tags › Delete");
            var id = InputHelper.ReadGuid("Tag ID");
            if (!InputHelper.ReadYesNo($"Delete tag {id}?", false)) { ConsoleHelper.WaitForKey(); return; }
            await _natyClient.V3.Tags.DeleteAsync(id);
            ConsoleHelper.WriteSuccess("Tag deleted.");
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Contacts

        private async Task ShowV3ContactsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Contacts");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine("  3. Create");
                Console.WriteLine("  4. Update (full)");
                Console.WriteLine("  5. Patch (partial)");
                Console.WriteLine("  6. Delete");
                Console.WriteLine("  7. Block");
                Console.WriteLine("  8. Unblock");
                Console.WriteLine("  9. Archive");
                Console.WriteLine("  A. Unarchive");
                Console.WriteLine("  B. Attachments");
                Console.WriteLine("  C. Custom fields (groups and definitions)");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListContactsAsync(); break;
                    case ConsoleKey.D7 or ConsoleKey.NumPad7: await V3ContactStateAsync("Block"); break;
                    case ConsoleKey.D8 or ConsoleKey.NumPad8: await V3ContactStateAsync("Unblock"); break;
                    case ConsoleKey.D9 or ConsoleKey.NumPad9: await V3ContactStateAsync("Archive"); break;
                    case ConsoleKey.A: await V3ContactStateAsync("Unarchive"); break;
                    case ConsoleKey.B: await ShowV3ContactAttachmentsMenuAsync(); break;
                    case ConsoleKey.C: await ShowV3CustomFieldsMenuAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetContactAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3CreateContactAsync(); break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4: await V3UpdateContactAsync(); break;
                    case ConsoleKey.D5 or ConsoleKey.NumPad5: await V3PatchContactAsync(); break;
                    case ConsoleKey.D6 or ConsoleKey.NumPad6: await V3DeleteContactAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListContactsAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Contacts › List");
            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
            var search = InputHelper.ReadString("Search (name/number/email, blank for all)", required: false);
            var filter = new ContactFilter
            {
                Page = page, Limit = limit,
                Search = string.IsNullOrWhiteSpace(search) ? null : search,
                OrderBy = "name", OrderDir = "asc"
            };
            var result = await _natyClient.V3.Contacts.ListAsync(filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetContactAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Contacts › Get");
            var id = InputHelper.ReadGuid("Contact ID");
            var result = await _natyClient.V3.Contacts.GetAsync(id);
            ConsoleHelper.WriteSuccess($"{result.Name} — {result.Number}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3CreateContactAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Contacts › Create");
            var name = InputHelper.ReadString("Name");
            var number = InputHelper.ReadString("Phone number (e.g. 5511999999999)");
            var treatmentName = InputHelper.ReadString("Treatment name (blank to skip)", required: false);
            var email = InputHelper.ReadString("Email (blank to skip)", required: false);
            var request = new ContactRequest
            {
                Name = name,
                Number = number,
                TreatmentName = string.IsNullOrWhiteSpace(treatmentName) ? null : treatmentName,
                Email = string.IsNullOrWhiteSpace(email) ? null : email
            };
            var result = await _natyClient.V3.Contacts.CreateAsync(request);
            ConsoleHelper.WriteSuccess($"Created: {result.Id}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3UpdateContactAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Contacts › Update");
            var id = InputHelper.ReadGuid("Contact ID");
            var name = InputHelper.ReadString("Name");
            var number = InputHelper.ReadString("Phone number");
            var treatmentName = InputHelper.ReadString("Treatment name (blank to skip)", required: false);
            var email = InputHelper.ReadString("Email (blank to skip)", required: false);
            var request = new ContactRequest
            {
                Name = name,
                Number = number,
                TreatmentName = string.IsNullOrWhiteSpace(treatmentName) ? null : treatmentName,
                Email = string.IsNullOrWhiteSpace(email) ? null : email
            };
            var result = await _natyClient.V3.Contacts.UpdateAsync(id, request);
            ConsoleHelper.WriteSuccess("Contact updated.");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3PatchContactAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Contacts › Patch");
            var id = InputHelper.ReadGuid("Contact ID");
            ConsoleHelper.WriteInfo("Leave blank to keep existing value.");
            var name = InputHelper.ReadString("Name (blank to skip)", required: false);
            var treatmentName = InputHelper.ReadString("Treatment name (blank to skip)", required: false);
            var email = InputHelper.ReadString("Email (blank to skip)", required: false);
            var request = new ContactRequest
            {
                Name = string.IsNullOrWhiteSpace(name) ? null : name,
                TreatmentName = string.IsNullOrWhiteSpace(treatmentName) ? null : treatmentName,
                Email = string.IsNullOrWhiteSpace(email) ? null : email
            };
            var result = await _natyClient.V3.Contacts.PatchAsync(id, request);
            ConsoleHelper.WriteSuccess("Contact patched.");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3DeleteContactAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Contacts › Delete");
            var id = InputHelper.ReadGuid("Contact ID");
            if (!InputHelper.ReadYesNo($"Delete contact {id}?", false)) { ConsoleHelper.WaitForKey(); return; }
            await _natyClient.V3.Contacts.DeleteAsync(id);
            ConsoleHelper.WriteSuccess("Contact deleted.");
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Tickets

        private async Task ShowV3TicketsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Tickets");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine("  3. Create");
                Console.WriteLine("  4. Update status / queue / user");
                Console.WriteLine("  5. List messages");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListTicketsAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetTicketAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3CreateTicketAsync(); break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4: await V3PatchTicketAsync(); break;
                    case ConsoleKey.D5 or ConsoleKey.NumPad5: await V3ListTicketMessagesAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListTicketsAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tickets › List");
            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
            var status = InputHelper.ReadString("Status (OPEN/PENDING/CLOSED, blank for all)", required: false);
            var filter = new TicketFilter
            {
                Page = page, Limit = limit,
                Status = string.IsNullOrWhiteSpace(status) ? null : status,
                OrderBy = "updatedAt", OrderDir = "desc"
            };
            var result = await _natyClient.V3.Tickets.ListAsync(filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetTicketAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tickets › Get");
            var id = InputHelper.ReadGuid("Ticket ID");
            var result = await _natyClient.V3.Tickets.GetAsync(id);
            ConsoleHelper.WriteSuccess($"Status: {result.Status}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3CreateTicketAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tickets › Create");
            var contactId = InputHelper.ReadGuid("Contact ID");
            var status = InputHelper.ReadString("Initial status (OPEN/PENDING, blank=OPEN)", required: false, defaultValue: "OPEN");
            var queueIdStr = InputHelper.ReadString("Queue ID (blank to skip)", required: false);
            var userIdStr = InputHelper.ReadString("User ID (blank to skip)", required: false);
            var request = new TicketRequest
            {
                ContactId = contactId,
                Status = status,
                QueueId = Guid.TryParse(queueIdStr, out var qid) ? qid : (Guid?)null,
                UserId = Guid.TryParse(userIdStr, out var uid) ? uid : (Guid?)null
            };
            var result = await _natyClient.V3.Tickets.CreateAsync(request);
            ConsoleHelper.WriteSuccess($"Ticket created: {result.Id}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3PatchTicketAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tickets › Update");
            var id = InputHelper.ReadGuid("Ticket ID");
            var status = InputHelper.ReadString("New status (OPEN/PENDING/CLOSED, blank to keep)", required: false);
            var queueIdStr = InputHelper.ReadString("New Queue ID (blank to keep)", required: false);
            var userIdStr = InputHelper.ReadString("New User ID (blank to keep)", required: false);
            var request = new TicketPatchRequest
            {
                Status = string.IsNullOrWhiteSpace(status) ? null : status,
                QueueId = Guid.TryParse(queueIdStr, out var qid) ? qid : (Guid?)null,
                UserId = Guid.TryParse(userIdStr, out var uid) ? uid : (Guid?)null
            };
            var result = await _natyClient.V3.Tickets.PatchAsync(id, request);
            ConsoleHelper.WriteSuccess($"Ticket updated. Status: {result.Status}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3ListTicketMessagesAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Tickets › Messages");
            var ticketId = InputHelper.ReadGuid("Ticket ID");
            var limit = InputHelper.ReadInt("Limit", defaultValue: 20, min: 1, max: 100);
            var orderDir = InputHelper.ReadString("Order (asc/desc)", defaultValue: "desc", required: false);
            var filter = new TicketMessagesFilter
            {
                Limit = limit,
                OrderDir = string.IsNullOrWhiteSpace(orderDir) ? "desc" : orderDir
            };
            var result = await _natyClient.V3.Tickets.ListMessagesAsync(ticketId, filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Messages

        private async Task ShowV3MessagesMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Messages");
                Console.WriteLine("  1. Send message to ticket");
                Console.WriteLine("  2. Send media message to ticket");
                Console.WriteLine("  3. Add internal note to ticket");
                Console.WriteLine("  4. Get message by ID");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3SendTextMessageAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3SendMediaMessageAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3AddNoteAsync(); break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4: await V3GetMessageAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3SendTextMessageAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Messages › Send Text");
            var ticketId = InputHelper.ReadGuid("Ticket ID");
            var body = InputHelper.ReadString("Message body");
            var request = new SendMessageRequestV3 { TicketId = ticketId, Body = body, IsNote = false };
            var result = await _natyClient.V3.Messages.SendAsync(request);
            ConsoleHelper.WriteSuccess($"Message sent: {result.Id}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3SendMediaMessageAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Messages › Send Media");
            var ticketId = InputHelper.ReadGuid("Ticket ID");
            var mediaKey = InputHelper.ReadString("Media key (upload a media first)");
            var mediaType = InputHelper.ReadString("Media type (image/document/video/audio)");
            var caption = InputHelper.ReadString("Caption (blank to skip)", required: false);
            var request = new SendMessageRequestV3
            {
                TicketId = ticketId,
                MediaKey = mediaKey,
                MediaType = mediaType,
                Body = string.IsNullOrWhiteSpace(caption) ? null : caption,
                IsNote = false
            };
            var result = await _natyClient.V3.Messages.SendAsync(request);
            ConsoleHelper.WriteSuccess($"Media message sent: {result.Id}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3AddNoteAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Messages › Add Note");
            var ticketId = InputHelper.ReadGuid("Ticket ID");
            var body = InputHelper.ReadString("Note content");
            var request = new SendMessageRequestV3 { TicketId = ticketId, Body = body, IsNote = true };
            var result = await _natyClient.V3.Messages.SendAsync(request);
            ConsoleHelper.WriteSuccess($"Note added: {result.Id}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Medias

        private async Task ShowV3MediasMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Medias");
                Console.WriteLine("  1. Upload file");
                Console.WriteLine("  2. Get by key");
                Console.WriteLine("  3. Delete by key");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3UploadMediaAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetMediaAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3DeleteMediaAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3UploadMediaAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Medias › Upload");
            var filePath = InputHelper.ReadFilePath("File path");
            var mimeType = InputHelper.ReadString("MIME type (e.g. image/jpeg, application/pdf)");
            var fileName = Path.GetFileName(filePath);
            await using var stream = File.OpenRead(filePath);
            var items = new[] { new MediaUploadItem(fileName, stream, mimeType) };
            var result = await _natyClient.V3.Medias.UploadAsync(items);
            ConsoleHelper.WriteSuccess("Upload complete.");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetMediaAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Medias › Get");
            var key = InputHelper.ReadString("Media key");
            var result = await _natyClient.V3.Medias.GetAsync(key);
            ConsoleHelper.WriteSuccess(result.MediaName ?? result.MediaKey);
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3DeleteMediaAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Medias › Delete");
            var key = InputHelper.ReadString("Media key");
            if (!InputHelper.ReadYesNo($"Delete media '{key}'?", false)) { ConsoleHelper.WaitForKey(); return; }
            await _natyClient.V3.Medias.DeleteAsync(key);
            ConsoleHelper.WriteSuccess("Media deleted.");
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Campaigns

        private async Task ShowV3CampaignsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Campaigns");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine("  3. Create (scheduled)");
                Console.WriteLine("  4. Create instant");
                Console.WriteLine("  5. Suspend");
                Console.WriteLine("  6. Resume");
                Console.WriteLine("  7. Delete");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListCampaignsAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetCampaignAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3CreateCampaignV3Async(instant: false); break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4: await V3CreateCampaignV3Async(instant: true); break;
                    case ConsoleKey.D5 or ConsoleKey.NumPad5: await V3SuspendCampaignAsync(); break;
                    case ConsoleKey.D6 or ConsoleKey.NumPad6: await V3ResumeCampaignAsync(); break;
                    case ConsoleKey.D7 or ConsoleKey.NumPad7: await V3DeleteCampaignV3Async(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListCampaignsAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Campaigns › List");
            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
            var status = InputHelper.ReadString("Status (SCHEDULED/ACTIVE/SUSPENDED/CONCLUDED, blank for all)", required: false);
            var filter = new CampaignFilterV3
            {
                Page = page, Limit = limit,
                Status = string.IsNullOrWhiteSpace(status) ? null : status,
                OrderBy = "createdAt", OrderDir = "desc"
            };
            var result = await _natyClient.V3.Campaigns.ListAsync(filter);
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetCampaignAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Campaigns › Get");
            var id = InputHelper.ReadGuid("Campaign ID");
            var result = await _natyClient.V3.Campaigns.GetAsync(id);
            ConsoleHelper.WriteSuccess($"{result.Name} — {result.Status}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3CreateCampaignV3Async(bool instant)
        {
            var title = instant ? "Create Instant Campaign" : "Create Scheduled Campaign";
            ConsoleHelper.WriteHeader($"V3 › Campaigns › {title}");

            var name = InputHelper.ReadString("Campaign name");
            var whatsappIdStr = InputHelper.ReadString("WhatsApp connection ID (blank to use channelId)", required: false);
            var channelIdStr = InputHelper.ReadString("Channel ID (blank to use whatsappId)", required: false);
            var globalBody = InputHelper.ReadString("Global message body (blank to set per-recipient)", required: false);
            var ticketStatus = InputHelper.ReadString("Ticket status after send (OPEN/PENDING/CLOSED)", defaultValue: "OPEN", required: false);

            ConsoleHelper.WriteInfo("Add recipients (enter blank number to stop):");
            var messages = new List<CampaignMessageItem>();
            while (true)
            {
                var number = InputHelper.ReadString($"  Recipient {messages.Count + 1} phone (blank to finish)", required: false);
                if (string.IsNullOrWhiteSpace(number)) break;
                var recipientName = InputHelper.ReadString("  Name", required: false);
                messages.Add(new CampaignMessageItem
                {
                    Contact = new CampaignContactItem
                    {
                        Number = number,
                        Name = string.IsNullOrWhiteSpace(recipientName) ? null : recipientName
                    }
                });
                if (messages.Count >= (instant ? 5 : 100)) break;
            }

            if (messages.Count == 0)
            {
                ConsoleHelper.WriteWarning("No recipients added. Operation cancelled.");
                ConsoleHelper.WaitForKey();
                return;
            }

            CampaignTimingRequest timing = null;
            if (!instant)
            {
                var startTime = InputHelper.ReadString("Start time (HH:mm)", defaultValue: "08:00");
                var endTime = InputHelper.ReadString("End time (HH:mm)", defaultValue: "18:00");
                timing = new CampaignTimingRequest { StartTime = startTime, EndTime = endTime };
            }

            var request = new CampaignRequestV3
            {
                Name = name,
                WhatsappId = Guid.TryParse(whatsappIdStr, out var wid) ? wid : (Guid?)null,
                ChannelId = Guid.TryParse(channelIdStr, out var cid) ? cid : (Guid?)null,
                TicketStatus = ticketStatus,
                GlobalBody = string.IsNullOrWhiteSpace(globalBody) ? null : globalBody,
                Timing = timing,
                Messages = messages
            };

            var result = instant
                ? await _natyClient.V3.Campaigns.CreateInstantAsync(request)
                : await _natyClient.V3.Campaigns.CreateAsync(request);

            ConsoleHelper.WriteSuccess($"Campaign created: {result.Id} — {result.Status}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3SuspendCampaignAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Campaigns › Suspend");
            var id = InputHelper.ReadGuid("Campaign ID");
            if (!InputHelper.ReadYesNo($"Suspend campaign {id}?", false)) { ConsoleHelper.WaitForKey(); return; }
            await _natyClient.V3.Campaigns.SuspendAsync(id);
            ConsoleHelper.WriteSuccess("Campaign suspended.");
            ConsoleHelper.WaitForKey();
        }

        private async Task V3ResumeCampaignAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Campaigns › Resume");
            var id = InputHelper.ReadGuid("Campaign ID");
            await _natyClient.V3.Campaigns.ResumeAsync(id);
            ConsoleHelper.WriteSuccess("Campaign resumed.");
            ConsoleHelper.WaitForKey();
        }

        private async Task V3DeleteCampaignV3Async()
        {
            ConsoleHelper.WriteHeader("V3 › Campaigns › Delete");
            var id = InputHelper.ReadGuid("Campaign ID");
            if (!InputHelper.ReadYesNo($"Delete campaign {id}?", false)) { ConsoleHelper.WaitForKey(); return; }
            await _natyClient.V3.Campaigns.DeleteAsync(id);
            ConsoleHelper.WriteSuccess("Campaign deleted.");
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Webhooks

        private async Task ShowV3WebhooksMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Webhooks");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine("  3. Create");
                Console.WriteLine("  4. Update");
                Console.WriteLine("  5. Delete");
                Console.WriteLine("  6. Test");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3ListWebhooksAsync(); break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2: await V3GetWebhookAsync(); break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3: await V3CreateWebhookAsync(); break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4: await V3UpdateWebhookAsync(); break;
                    case ConsoleKey.D5 or ConsoleKey.NumPad5: await V3DeleteWebhookAsync(); break;
                    case ConsoleKey.D6 or ConsoleKey.NumPad6: await V3TestWebhookAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3ListWebhooksAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Webhooks › List");
            var result = await _natyClient.V3.Webhooks.ListAsync(new PaginationRequest { Page = 1, Limit = 50 });
            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3GetWebhookAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Webhooks › Get");
            var id = InputHelper.ReadGuid("Webhook ID");
            var result = await _natyClient.V3.Webhooks.GetAsync(id);
            ConsoleHelper.WriteSuccess($"{result.Endpoint} — active: {result.IsActive}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3CreateWebhookAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Webhooks › Create");
            var endpoint = InputHelper.ReadString("Endpoint URL (https://...)");
            ConsoleHelper.WriteInfo("Available triggers:");
            Console.WriteLine("  ticket.created, ticket.updated, ticket.closed");
            Console.WriteLine("  message.received, message.sent, message.ack");
            Console.WriteLine("  contact.created, contact.updated");
            Console.WriteLine("  campaign.created, campaign.status_changed, connection.status_changed");
            var triggersInput = InputHelper.ReadString("Triggers (comma-separated)");
            var secret = InputHelper.ReadString("Secret (blank to skip)", required: false);
            var triggers = triggersInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var request = new WebhookRequest
            {
                Endpoint = endpoint,
                Triggers = triggers,
                Secret = string.IsNullOrWhiteSpace(secret) ? null : secret
            };
            var result = await _natyClient.V3.Webhooks.CreateAsync(request);
            ConsoleHelper.WriteSuccess($"Webhook created: {result.Id}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3UpdateWebhookAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Webhooks › Update");
            var id = InputHelper.ReadGuid("Webhook ID");
            var endpoint = InputHelper.ReadString("New endpoint URL (blank to keep)", required: false);
            var activeStr = InputHelper.ReadString("Active? (true/false, blank to keep)", required: false);
            bool? active = activeStr switch { "true" => true, "false" => false, _ => null };
            var request = new WebhookUpdateRequest
            {
                Endpoint = string.IsNullOrWhiteSpace(endpoint) ? null : endpoint,
                IsActive = active
            };
            var result = await _natyClient.V3.Webhooks.UpdateAsync(id, request);
            ConsoleHelper.WriteSuccess($"Webhook updated. Active: {result.IsActive}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3DeleteWebhookAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Webhooks › Delete");
            var id = InputHelper.ReadGuid("Webhook ID");
            if (!InputHelper.ReadYesNo($"Delete webhook {id}?", false)) { ConsoleHelper.WaitForKey(); return; }
            await _natyClient.V3.Webhooks.DeleteAsync(id);
            ConsoleHelper.WriteSuccess("Webhook deleted.");
            ConsoleHelper.WaitForKey();
        }

        private async Task V3TestWebhookAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Webhooks › Test");
            var id = InputHelper.ReadGuid("Webhook ID");
            await _natyClient.V3.Webhooks.TestAsync(id);
            ConsoleHelper.WriteSuccess("Test delivery triggered.");
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — ChatFlow

        private async Task ShowV3ChatFlowMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › ChatFlow");
                Console.WriteLine("  1. Trigger flow");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1: await V3TriggerChatFlowAsync(); break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private async Task V3TriggerChatFlowAsync()
        {
            ConsoleHelper.WriteHeader("V3 › ChatFlow › Trigger");
            var chatFlowId = InputHelper.ReadGuid("ChatFlow ID");
            var whatsappId = InputHelper.ReadGuid("WhatsApp connection ID");
            var number = InputHelper.ReadString("Contact phone number");
            await _natyClient.V3.ChatFlow.TriggerAsync(chatFlowId, whatsappId, number);
            ConsoleHelper.WriteSuccess("ChatFlow triggered.");
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Usage

        private async Task V3GetUsageAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Usage");
            var result = await _natyClient.V3.Usage.GetAsync();
            ConsoleHelper.WriteSuccess($"Used: {result.Used} / {result.Limit} — {result.SubscriptionStatus}");
            ConsoleHelper.WriteInfo($"Reset at: {result.ResetAt:yyyy-MM-dd}");
            ConsoleHelper.WriteSeparator();
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        #endregion
    }
}

