using System.Diagnostics;
using System.Text;
using Naty.Core;
using Naty.Core.Exceptions;
using Naty.Core.Models.V3;

namespace Naty.Example.Cli
{
    /// <summary>
    /// Non-interactive contract check of the SDK against a real Naty environment.
    ///
    /// Default mode is READ-ONLY. With <c>--write</c> it also runs a scenario that creates, changes and then removes
    /// its own data (tag, custom-field group/definition, contact with attachment). It never sends messages or campaigns.
    /// </summary>
    public sealed class SmokeRunner
    {
        private enum Outcome { Pass, Fail, Skip }

        private sealed record Result(string Name, Outcome Outcome, TimeSpan Elapsed, string Detail);

        private sealed class SkipException : Exception
        {
            public SkipException(string reason) : base(reason) { }
        }

        private sealed class ContractException : Exception
        {
            public ContractException(string message) : base(message) { }
        }

        private readonly INatyClient _client;
        private readonly List<Result> _results = new();
        private readonly List<(string Name, Func<Task> Undo)> _cleanup = new();

        public SmokeRunner(INatyClient client) => _client = client;

        public async Task<int> RunAsync(bool write, CancellationToken ct)
        {
            ConsoleHelperHeader(write);

            await ReadOnlyAsync(ct);

            if (write)
                await WriteScenarioAsync(ct);

            return Summarize();
        }

        // ───────────────────────────── read-only ─────────────────────────────

        private async Task ReadOnlyAsync(CancellationToken ct)
        {
            var v3 = _client.V3;
            Section("Cancellation");
            await Check("cancelled token aborts before sending", async () =>
            {
                using var cts = new CancellationTokenSource();
                cts.Cancel();
                try
                {
                    await v3.Usage.GetAsync(cts.Token);
                }
                catch (OperationCanceledException)
                {
                    return "OperationCanceledException as expected";
                }
                throw new ContractException("expected OperationCanceledException");
            });

            Section("API v3 — account");
            await Check("health", async () =>
            {
                var h = await v3.GetHealthAsync(ct);
                Expect(h != null && h.Status == "OK", $"status was '{h?.Status}'");
                return $"version {h.Version}";
            });
            await Check("usage", async () =>
            {
                var u = await v3.Usage.GetAsync(ct);
                Expect(u?.Messages != null, "messages block missing");
                Expect(u.Subscription != null, "subscription block missing");
                return $"{u.Used}/{u.Limit} messages, subscription {u.SubscriptionStatus}";
            });

            Section("API v3 — catalog");
            await ListAndGet("connections",
                () => v3.Connections.ListAsync(new ConnectionFilter { Page = 1, Limit = 5 }, ct),
                i => i.Id, id => v3.Connections.GetAsync(id, ct),
                (list, one) => Expect(one.Id == list.Id, "get returned a different id"));

            await ListAndGet("channels",
                () => v3.Channels.ListAsync(new PaginationRequest { Page = 1, Limit = 5 }, ct),
                i => i.Id, id => v3.Channels.GetAsync(id, ct),
                (list, one) => Expect(one.Connections != null, "'connections' not populated"));

            await ListAndGet("queues",
                () => v3.Queues.ListAsync(new QueueFilter { Page = 1, Limit = 5 }, ct),
                i => i.Id, id => v3.Queues.GetAsync(id, ct),
                (list, one) => Expect(!string.IsNullOrEmpty(one.Name), "name empty"));

            await ListAndGet("users",
                () => v3.Users.ListAsync(new UserFilter { Page = 1, Limit = 5 }, ct),
                i => i.Id, id => v3.Users.GetAsync(id, ct),
                (list, one) => Expect(!string.IsNullOrEmpty(one.Email), "email empty"));

            await ListAndGet<TagInfo>("tags",
                () => v3.Tags.ListAsync(new TagFilter { Page = 1, Limit = 5 }, ct),
                i => i.Id, null, null);

            Section("API v3 — contacts");
            Guid? contactId = null;
            await ListAndGet("contacts",
                () => v3.Contacts.ListAsync(new ContactFilter { Page = 1, Limit = 5 }, ct),
                i => i.Id, async id =>
                {
                    contactId = id;
                    return await v3.Contacts.GetAsync(id, ct);
                },
                (list, one) =>
                {
                    Expect(!string.IsNullOrEmpty(one.Number), "number empty");
                });
            await Check("contact attachments", async () =>
            {
                if (contactId == null) throw new SkipException("no contact available");
                var items = (await v3.Contacts.ListAttachmentsAsync(contactId.Value, ct)).ToList();
                return $"{items.Count} attachment(s)";
            });
            await Check("custom-field groups (with definitions)", async () =>
            {
                var groups = (await v3.ContactCustomFields.ListGroupsAsync(
                    new CustomFieldGroupListOptions { IncludeDefinitions = true, IncludeInactive = true }, ct)).ToList();
                return $"{groups.Count} group(s)";
            });
            await Check("custom-field definitions", async () =>
            {
                var defs = (await v3.ContactCustomFields.ListDefinitionsAsync(true, ct)).ToList();
                return $"{defs.Count} definition(s)";
            });

            Section("API v3 — tickets & messages");
            Guid? ticketId = null;
            await ListAndGet("tickets",
                () => v3.Tickets.ListAsync(new TicketFilter { Page = 1, Limit = 5 }, ct),
                i => i.Id, async id =>
                {
                    ticketId = id;
                    return await v3.Tickets.GetAsync(id, ct);
                },
                (list, one) =>
                {
                    Expect(one.Contact != null, "nested 'contact' missing");
                    Expect(one.ContactId != Guid.Empty, "ContactId not derived from contact");
                });
            await Check("ticket messages + message detail", async () =>
            {
                if (ticketId == null) throw new SkipException("no ticket available");
                var page = await v3.Tickets.ListMessagesAsync(ticketId.Value, new TicketMessagesFilter { Page = 1, Limit = 3 }, ct);
                var first = page.Data?.FirstOrDefault();
                if (first == null) throw new SkipException("ticket has no messages");
                Expect(first.Id != Guid.Empty, "message Id empty");
                var detail = await v3.Messages.GetAsync(first.Id, ct);
                Expect(detail.TicketId == ticketId.Value, "detail.TicketId differs");
                return $"{page.Pagination?.Total ?? 0} message(s); detail ack '{detail.AckLabel}'";
            });

            Section("API v3 — campaigns, templates, webhooks");
            await ListAndGet("campaigns",
                () => v3.Campaigns.ListAsync(new CampaignFilterV3 { Page = 1, Limit = 5 }, ct),
                i => i.Id, id => v3.Campaigns.GetAsync(id, ct),
                (list, one) =>
                {
                    Expect(one.Metrics != null, "detail 'metrics' missing");
                    Expect(one.Timing != null, "detail 'timing' missing");
                });
            await Check("meta templates list", async () =>
            {
                var page = await v3.MetaTemplates.ListAsync(new MetaTemplateFilter { Page = 1, Limit = 5 }, ct);
                var first = page.Data?.FirstOrDefault();
                if (first != null)
                {
                    var one = await v3.MetaTemplates.GetAsync(first.Id.ToString(), ct);
                    Expect(one.Id == first.Id, "get returned a different id");
                }
                return $"{page.Pagination?.Total ?? 0} template(s), sync {page.Sync?.Status ?? "n/a"}";
            });
            await ListAndGet<WebhookInfo>("webhooks",
                () => v3.Webhooks.ListAsync(new PaginationRequest { Page = 1, Limit = 5 }, ct),
                i => i.Id, id => v3.Webhooks.GetAsync(id, ct), null);

            Section("API v2");
            await Check("v2 queues", async () => $"{(await _client.QueueService.ListAsync(ct)).Count()} item(s)");
            await Check("v2 channels", async () => $"{(await _client.ChannelService.ListAsync(ct)).Count()} item(s)");
            await Check("v2 users", async () => $"{(await _client.UserService.ListAsync(ct)).Count()} item(s)");
            await Check("v2 whatsapps", async () => $"{(await _client.WhatsappService.ListAsync(ct)).Count()} item(s)");
            await Check("v2 langchain config (needs read:langchain-config)", async () =>
            {
                try
                {
                    var cfg = await _client.LangchainConfigService.GetAsync(ct);
                    return cfg == null ? "empty response" : $"model {cfg.LlmProvider}/{cfg.LlmModel}";
                }
                catch (Exception ex) when (ex.Message.Contains("403") || ex.Message.Contains("404") || ex.Message.Contains("401"))
                {
                    throw new SkipException("token has no access to /api/v2/config: " + ex.Message);
                }
            });
        }

        // ───────────────────────────── write scenario ─────────────────────────────

        private async Task WriteScenarioAsync(CancellationToken ct)
        {
            var v3 = _client.V3;
            var stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var prefix = $"sdk-smoke-{stamp}";
            Section($"WRITE scenario (prefix '{prefix}', cleaned up at the end)");

            try
            {
                Guid tagId = default;
                await Check("tag create → update → delete", async () =>
                {
                    var created = await v3.Tags.CreateAsync(new TagRequest { Name = prefix, Color = "#336699", Origin = TagOrigin.Contact }, ct);
                    tagId = created.Id;
                    OnCleanup("tag", () => v3.Tags.DeleteAsync(tagId, CancellationToken.None));
                    Expect(created.Id != Guid.Empty, "created tag has empty id");
                    var updated = await v3.Tags.UpdateAsync(tagId, new TagRequest { Name = prefix + "-b", Color = "#336699", Origin = TagOrigin.Contact }, ct);
                    Expect(updated.Name == prefix + "-b", $"name was '{updated.Name}'");
                    return "ok";
                });

                Guid groupId = default;
                await Check("custom-field group create → update", async () =>
                {
                    var g = await v3.ContactCustomFields.CreateGroupAsync(new CustomFieldGroupRequest { Name = prefix }, ct);
                    groupId = g.Id;
                    OnCleanup("custom-field group", () => v3.ContactCustomFields.DeleteGroupAsync(groupId, CancellationToken.None));
                    Expect(g.Id != Guid.Empty, "group id empty");
                    var u = await v3.ContactCustomFields.UpdateGroupAsync(groupId, new CustomFieldGroupRequest { Name = prefix + "-b", CollapsedByDefault = true }, ct);
                    Expect(u.CollapsedByDefault, "collapsedByDefault not applied");
                    return "ok";
                });

                Guid defId = default;
                await Check("custom-field definition create → update → reorder", async () =>
                {
                    if (groupId == default) throw new SkipException("group not created");
                    var d = await v3.ContactCustomFields.CreateDefinitionAsync(new CustomFieldDefinitionRequest
                    {
                        Name = prefix, FieldType = CustomFieldTypes.Text, GroupId = groupId,
                    }, ct);
                    defId = d.Id;
                    OnCleanup("custom-field definition", () => v3.ContactCustomFields.DeleteDefinitionAsync(defId, CancellationToken.None));
                    var u = await v3.ContactCustomFields.UpdateDefinitionAsync(defId, new CustomFieldDefinitionRequest { Name = prefix + "-b", FieldType = CustomFieldTypes.Text, GroupId = groupId }, ct);
                    Expect(u.Name == prefix + "-b", "name not updated");
                    var order = await v3.ContactCustomFields.ReorderDefinitionsAsync(new CustomFieldDefinitionReorderRequest { OrderedDefinitionIds = new[] { defId }, GroupId = groupId }, ct);
                    Expect(order.Any(x => x.Id == defId), "reorder result lacks the definition");
                    return "ok";
                });

                Guid contactId = default;
                await Check("contact create with custom field by definitionId", async () =>
                {
                    var number = "5500" + Random.Shared.NextInt64(100_000_000, 999_999_999);
                    var request = new ContactRequest
                    {
                        Name = prefix, Number = number, Tags = tagId == default ? null : new[] { tagId },
                    };
                    if (defId != default)
                        request.CustomFields = new[] { new ContactExtraField { DefinitionId = defId, Value = "valor" } };
                    var c = await v3.Contacts.CreateAsync(request, ct);
                    contactId = c.Id;
                    OnCleanup("contact", () => v3.Contacts.DeleteAsync(contactId, CancellationToken.None));
                    Expect(c.Id != Guid.Empty, "contact id empty");
                    if (defId != default)
                        Expect(c.CustomFields?.Any(f => f.DefinitionId == defId) == true, "custom field by definitionId not returned");
                    return $"number {number}";
                });

                await Check("contact patch", async () =>
                {
                    if (contactId == default) throw new SkipException("contact not created");
                    var c = await v3.Contacts.PatchAsync(contactId, new ContactRequest { TreatmentName = "SDK" }, ct);
                    Expect(c.TreatmentName == "SDK", $"treatmentName was '{c.TreatmentName}'");
                    return "ok";
                });

                await Check("contact block → unblock", async () =>
                {
                    if (contactId == default) throw new SkipException("contact not created");
                    var blocked = await v3.Contacts.BlockAsync(contactId, new ContactBlockRequest { BlockedUntil = DateTimeOffset.UtcNow.AddHours(1) }, ct);
                    Expect(blocked.IsBlocked, "isBlocked false after block");
                    var open = await v3.Contacts.UnblockAsync(contactId, ct);
                    Expect(!open.IsBlocked, "isBlocked true after unblock");
                    return "ok";
                });

                await Check("contact archive → unarchive", async () =>
                {
                    if (contactId == default) throw new SkipException("contact not created");
                    var archived = await v3.Contacts.ArchiveAsync(contactId, ct);
                    Expect(archived.IsArchived, "isArchived false after archive");
                    var back = await v3.Contacts.UnarchiveAsync(contactId, ct);
                    Expect(!back.IsArchived, "isArchived true after unarchive");
                    return "ok";
                });

                await Check("contact attachment upload → list → delete", async () =>
                {
                    if (contactId == default) throw new SkipException("contact not created");
                    var bytes = Encoding.UTF8.GetBytes("naty sdk smoke test");
                    var uploaded = (await v3.Contacts.UploadAttachmentsAsync(contactId,
                        new[] { new MediaUploadItem("sdk-smoke.txt", new MemoryStream(bytes), "text/plain") }, ct)).ToList();
                    Expect(uploaded.Count >= 1, "no attachment returned");
                    var mine = uploaded.First(a => a.Filename == "sdk-smoke.txt");
                    await v3.Contacts.DeleteAttachmentAsync(contactId, mine.Id, ct);
                    var after = (await v3.Contacts.ListAttachmentsAsync(contactId, ct)).ToList();
                    Expect(after.All(a => a.Id != mine.Id), "attachment still listed after delete");
                    return "ok";
                });
            }
            finally
            {
                await RunCleanupAsync();
            }
        }

        private void OnCleanup(string name, Func<Task> undo) => _cleanup.Insert(0, (name, undo));

        private async Task RunCleanupAsync()
        {
            if (_cleanup.Count == 0)
                return;
            Section("Cleanup");
            foreach (var (name, undo) in _cleanup)
                await Check($"delete {name}", async () =>
                {
                    await undo();
                    return "removed";
                });
            _cleanup.Clear();
        }

        // ───────────────────────────── plumbing ─────────────────────────────

        private async Task ListAndGet<T>(
            string name,
            Func<Task<PaginatedResult<T>>> list,
            Func<T, Guid> id,
            Func<Guid, Task<T>> get,
            Action<T, T> assertContract)
            where T : class
        {
            await Check($"{name} list", async () =>
            {
                var page = await list();
                Expect(page != null, "null page");
                Expect(page.Data != null, "null data");
                Expect(page.Pagination != null, "pagination missing");
                Expect(page.Pagination.Page >= 1 && page.Pagination.Limit >= 1, "pagination page/limit not populated");
                var first = page.Data.FirstOrDefault();
                if (first != null)
                    Expect(id(first) != Guid.Empty, "first item has empty Id (mapping problem)");
                return $"{page.Pagination.Total} total, {page.Data.Count()} in page {page.Pagination.Page}/{page.Pagination.TotalPages}";
            });

            if (get == null)
                return;

            await Check($"{name} get", async () =>
            {
                var page = await list();
                var first = page.Data?.FirstOrDefault();
                if (first == null)
                    throw new SkipException("empty list");
                var one = await get(id(first));
                Expect(one != null, "null item");
                assertContract?.Invoke(first, one);
                return $"id {id(first)}";
            });
        }

        private async Task Check(string name, Func<Task<string>> body)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                var detail = await body();
                Add(new Result(name, Outcome.Pass, sw.Elapsed, detail));
            }
            catch (SkipException ex)
            {
                Add(new Result(name, Outcome.Skip, sw.Elapsed, ex.Message));
            }
            catch (ContractException ex)
            {
                Add(new Result(name, Outcome.Fail, sw.Elapsed, "CONTRACT: " + ex.Message));
            }
            catch (NatyApiV3Exception ex)
            {
                var details = ex.Details.Count > 0 ? " [" + string.Join("; ", ex.Details) + "]" : "";
                Add(new Result(name, Outcome.Fail, sw.Elapsed,
                    $"HTTP {ex.StatusCode} {ex.Code}: {ex.ApiMessage}{details} (requestId {ex.RequestId})"));
            }
            catch (MaxRequestPerHourException ex)
            {
                Add(new Result(name, Outcome.Fail, sw.Elapsed,
                    $"RATE LIMIT {ex.Remaining}/{ex.Limit}, retry after {ex.RetryAfter.TotalSeconds:0}s"));
            }
            catch (OperationCanceledException)
            {
                Add(new Result(name, Outcome.Skip, sw.Elapsed, "cancelled"));
            }
            catch (Exception ex)
            {
                Add(new Result(name, Outcome.Fail, sw.Elapsed, $"{ex.GetType().Name}: {ex.Message}"));
            }
        }

        private static void Expect(bool condition, string message)
        {
            if (!condition)
                throw new ContractException(message);
        }

        private void Add(Result r)
        {
            _results.Add(r);
            var (tag, color) = r.Outcome switch
            {
                Outcome.Pass => ("PASS", ConsoleColor.Green),
                Outcome.Skip => ("SKIP", ConsoleColor.Yellow),
                _ => ("FAIL", ConsoleColor.Red),
            };
            Console.ForegroundColor = color;
            Console.Write($"  [{tag}] ");
            Console.ResetColor();
            Console.WriteLine($"{r.Name} ({r.Elapsed.TotalMilliseconds:0} ms) — {r.Detail}");
        }

        private static void Section(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"── {title}");
            Console.ResetColor();
        }

        private static void ConsoleHelperHeader(bool write)
        {
            Console.WriteLine("Naty.Core smoke test — " + (write ? "READ + WRITE scenario" : "READ-ONLY"));
        }

        private int Summarize()
        {
            var pass = _results.Count(r => r.Outcome == Outcome.Pass);
            var fail = _results.Count(r => r.Outcome == Outcome.Fail);
            var skip = _results.Count(r => r.Outcome == Outcome.Skip);
            Console.WriteLine();
            Console.WriteLine(new string('═', 60));
            Console.ForegroundColor = fail == 0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"  {pass} passed, {fail} failed, {skip} skipped");
            Console.ResetColor();
            foreach (var f in _results.Where(r => r.Outcome == Outcome.Fail))
                Console.WriteLine($"  ✗ {f.Name}: {f.Detail}");
            return fail == 0 ? 0 : 1;
        }
    }
}
