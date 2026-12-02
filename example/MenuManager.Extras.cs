using Naty.Core.Models;
using Naty.Core.Models.V3;

namespace Naty.Example.Cli
{
    /// <summary>Menus for the operations added after the first release of the example (users, contact states/attachments, custom fields, templates, health, AI config).</summary>
    public partial class MenuManager
    {
        #region V3 — Users (activation / deletion)

        private async Task V3ActivateUserAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Users › Activate");
            var id = InputHelper.ReadGuid("User ID");
            var result = await _natyClient.V3.Users.ActivateAsync(id);
            ConsoleHelper.WriteSuccess($"{result.Name} active: {result.IsActive}");
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3DeactivateUserAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Users › Deactivate");
            var id = InputHelper.ReadGuid("User ID");
            var options = ReadOpenTicketsOptions();
            var result = await _natyClient.V3.Users.DeactivateAsync(id, options);
            ConsoleHelper.WriteSuccess($"{result.Name} active: {result.IsActive}");
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task V3DeleteUserAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Users › Delete (asynchronous)");
            var id = InputHelper.ReadGuid("User ID");
            var options = ReadOpenTicketsOptions();
            if (!InputHelper.ReadYesNo($"Really request deletion of user {id}?", defaultValue: false))
                return;
            var result = await _natyClient.V3.Users.DeleteAsync(id, options);
            ConsoleHelper.WriteSuccess($"Deletion queued: {result?.DeletionQueued}, open tickets: {result?.OpenTicketsCount}");
            ConsoleHelper.WaitForKey();
        }

        private static UserOpenTicketsOptions ReadOpenTicketsOptions()
        {
            var action = InputHelper.ReadString("Open tickets action (transfer/unassign, blank if none)", required: false);
            if (string.IsNullOrWhiteSpace(action))
                return null;
            var options = new UserOpenTicketsOptions { OpenTicketsAction = action.Trim().ToLowerInvariant() };
            if (options.OpenTicketsAction == OpenTicketsActions.Transfer)
                options.TargetUserId = InputHelper.ReadGuid("Target user ID");
            return options;
        }

        #endregion

        #region V3 — Contacts (state, attachments, custom fields)

        private async Task V3ContactStateAsync(string action)
        {
            ConsoleHelper.WriteHeader($"V3 › Contacts › {action}");
            var id = InputHelper.ReadGuid("Contact ID");
            ContactInfoV3 result;
            switch (action)
            {
                case "Block":
                    var hours = InputHelper.ReadInt("Block for how many hours (0 = indefinitely)", defaultValue: 0, min: 0);
                    var request = hours > 0 ? new ContactBlockRequest { BlockedUntil = DateTimeOffset.UtcNow.AddHours(hours) } : null;
                    result = await _natyClient.V3.Contacts.BlockAsync(id, request);
                    break;
                case "Unblock": result = await _natyClient.V3.Contacts.UnblockAsync(id); break;
                case "Archive": result = await _natyClient.V3.Contacts.ArchiveAsync(id); break;
                default: result = await _natyClient.V3.Contacts.UnarchiveAsync(id); break;
            }
            ConsoleHelper.WriteSuccess($"{result.Name}: blocked={result.IsBlocked} (until {result.BlockedUntil:u}), archived={result.IsArchived}");
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        private async Task ShowV3ContactAttachmentsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Contacts › Attachments");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Upload file(s)");
                Console.WriteLine("  3. Delete");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1:
                        {
                            var contactId = InputHelper.ReadGuid("Contact ID");
                            ConsoleHelper.WriteJson(await _natyClient.V3.Contacts.ListAttachmentsAsync(contactId));
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.D2 or ConsoleKey.NumPad2:
                        {
                            var contactId = InputHelper.ReadGuid("Contact ID");
                            var path = InputHelper.ReadFilePath("File path");
                            await using var stream = File.OpenRead(path);
                            var item = new MediaUploadItem(Path.GetFileName(path), stream, GuessContentType(path));
                            var all = await _natyClient.V3.Contacts.UploadAttachmentsAsync(contactId, new[] { item });
                            ConsoleHelper.WriteSuccess($"Contact now has {all.Count()} attachment(s)");
                            ConsoleHelper.WriteJson(all);
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.D3 or ConsoleKey.NumPad3:
                        {
                            var contactId = InputHelper.ReadGuid("Contact ID");
                            var attachmentId = InputHelper.ReadGuid("Attachment ID");
                            await _natyClient.V3.Contacts.DeleteAttachmentAsync(contactId, attachmentId);
                            ConsoleHelper.WriteSuccess("Attachment deleted");
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        private static string GuessContentType(string path) => Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".txt" => "text/plain",
            ".csv" => "text/csv",
            _ => "application/octet-stream",
        };

        private async Task ShowV3CustomFieldsMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Contacts › Custom fields");
                Console.WriteLine("  1. List groups (with definitions)");
                Console.WriteLine("  2. Create group");
                Console.WriteLine("  3. Delete group");
                Console.WriteLine("  4. List definitions");
                Console.WriteLine("  5. Create definition");
                Console.WriteLine("  6. Delete definition");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                var cf = _natyClient.V3.ContactCustomFields;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1:
                        ConsoleHelper.WriteJson(await cf.ListGroupsAsync(new CustomFieldGroupListOptions { IncludeDefinitions = true }));
                        ConsoleHelper.WaitForKey();
                        break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2:
                        {
                            var name = InputHelper.ReadString("Group name");
                            ConsoleHelper.WriteJson(await cf.CreateGroupAsync(new CustomFieldGroupRequest { Name = name }));
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.D3 or ConsoleKey.NumPad3:
                        await cf.DeleteGroupAsync(InputHelper.ReadGuid("Group ID"));
                        ConsoleHelper.WriteSuccess("Group deleted");
                        ConsoleHelper.WaitForKey();
                        break;
                    case ConsoleKey.D4 or ConsoleKey.NumPad4:
                        ConsoleHelper.WriteJson(await cf.ListDefinitionsAsync(includeInactive: true));
                        ConsoleHelper.WaitForKey();
                        break;
                    case ConsoleKey.D5 or ConsoleKey.NumPad5:
                        {
                            var name = InputHelper.ReadString("Definition name");
                            var type = InputHelper.ReadString("Type (text, long_text, number, date, checkbox, single_select, multi_select)", defaultValue: CustomFieldTypes.Text);
                            var group = InputHelper.ReadString("Group ID (blank for none)", required: false);
                            var def = new CustomFieldDefinitionRequest
                            {
                                Name = name,
                                FieldType = type,
                                GroupId = Guid.TryParse(group, out var gid) ? gid : null,
                            };
                            ConsoleHelper.WriteJson(await cf.CreateDefinitionAsync(def));
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.D6 or ConsoleKey.NumPad6:
                        await cf.DeleteDefinitionAsync(InputHelper.ReadGuid("Definition ID"));
                        ConsoleHelper.WriteSuccess("Definition deleted");
                        ConsoleHelper.WaitForKey();
                        break;
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        #endregion

        #region V3 — Messages (detail)

        private async Task V3GetMessageAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Messages › Get by ID");
            var id = InputHelper.ReadGuid("Message ID");
            var result = await _natyClient.V3.Messages.GetAsync(id);
            ConsoleHelper.WriteSuccess($"{result.Sender?.Name}: {result.Body} [{result.AckLabel}]");
            ConsoleHelper.WriteJson(result);
            ConsoleHelper.WaitForKey();
        }

        #endregion

        #region V3 — Meta templates

        private async Task ShowV3MetaTemplatesMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V3 › Meta templates");
                Console.WriteLine("  1. List");
                Console.WriteLine("  2. Get by ID");
                Console.WriteLine("  3. Delete");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                var svc = _natyClient.V3.MetaTemplates;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1:
                        {
                            var page = InputHelper.ReadInt("Page", defaultValue: 1, min: 1);
                            var limit = InputHelper.ReadInt("Limit", defaultValue: 10, min: 1, max: 100);
                            var search = InputHelper.ReadString("Search (blank for all)", required: false);
                            var result = await svc.ListAsync(new MetaTemplateFilter
                            {
                                Page = page,
                                Limit = limit,
                                Search = string.IsNullOrWhiteSpace(search) ? null : search,
                            });
                            ConsoleHelper.WriteSuccess($"Total: {result.Pagination?.Total ?? 0} (sync: {result.Sync?.Status ?? "n/a"})");
                            ConsoleHelper.WriteJson(result);
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.D2 or ConsoleKey.NumPad2:
                        ConsoleHelper.WriteJson(await svc.GetAsync(InputHelper.ReadString("Template ID")));
                        ConsoleHelper.WaitForKey();
                        break;
                    case ConsoleKey.D3 or ConsoleKey.NumPad3:
                        {
                            var id = InputHelper.ReadString("Template ID");
                            if (!InputHelper.ReadYesNo($"Really delete template {id}?", defaultValue: false))
                                break;
                            ConsoleHelper.WriteJson(await svc.DeleteAsync(id));
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        #endregion

        #region V3 — Health / V2 — AI config

        private async Task V3HealthAsync()
        {
            ConsoleHelper.WriteHeader("V3 › Health");
            var health = await _natyClient.V3.GetHealthAsync();
            ConsoleHelper.WriteSuccess($"API v{health?.Version}: {health?.Status}");
            ConsoleHelper.WaitForKey();
        }

        private async Task ShowLangchainConfigMenuAsync()
        {
            ConsoleKey key;
            do
            {
                ConsoleHelper.WriteHeader("V2 › AI (Langchain) configuration");
                Console.WriteLine("  1. Show current configuration");
                Console.WriteLine("  2. Change model / max tokens / reranker");
                Console.WriteLine();
                Console.WriteLine("  ESC. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Select: ");
                key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1:
                        ConsoleHelper.WriteJson(await _natyClient.LangchainConfigService.GetAsync());
                        ConsoleHelper.WaitForKey();
                        break;
                    case ConsoleKey.D2 or ConsoleKey.NumPad2:
                        {
                            var model = InputHelper.ReadString("LLM model (blank to keep)", required: false);
                            var tokens = InputHelper.ReadInt("Max tokens (0 to keep)", defaultValue: 0, min: 0);
                            var reranker = InputHelper.ReadString("Reranker enabled? (true/false, blank to keep)", required: false);
                            var update = new UpdateLangchainConfigRequest
                            {
                                LlmModel = string.IsNullOrWhiteSpace(model) ? null : model,
                                MaxTokens = tokens > 0 ? tokens : null,
                                RerankerEnabled = bool.TryParse(reranker, out var r) ? r : null,
                            };
                            ConsoleHelper.WriteJson(await _natyClient.LangchainConfigService.UpdateAsync(update));
                            ConsoleHelper.WaitForKey();
                            break;
                        }
                    case ConsoleKey.Escape: return;
                }
            } while (true);
        }

        #endregion
    }
}
