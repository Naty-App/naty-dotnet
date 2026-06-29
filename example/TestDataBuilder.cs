using Naty.Core.Enums;
using Naty.Core.Models;
using Naty.Core.V2.Requests.CreateCampaign;
using Naty.Core.V2.Requests.SendMessage;

namespace Naty.Example.Cli
{
    public class TestDataBuilder
    {
        private readonly AppSettings _settings;

        public TestDataBuilder(AppSettings settings)
        {
            _settings = settings;
        }

        public CampaignRequest BuildCampaignRequest()
        {
            ConsoleHelper.WriteInfo("Building Campaign Request");
            Console.WriteLine();

            var request = new CampaignRequest
            {
                Name = InputHelper.ReadString("Campaign name", true),
                WhatsappId = GetWhatsappId()
            };

            if (InputHelper.ReadYesNo("Add Queue?", false))
            {
                request.QueueId = GetQueueId();
            }

            if (InputHelper.ReadYesNo("Add Channel?", false))
            {
                request.ChannelId = GetChannelId();
            }

            if (InputHelper.ReadYesNo("Add User?", false))
            {
                request.UserId = GetUserId();
            }

            if (InputHelper.ReadYesNo("Add schedule date?", false))
            {
                request.ScheduleStartDate = InputHelper.ReadDateTime("Schedule start date");
                request.TimezoneOffset = InputHelper.ReadInt("Timezone offset (minutes)", defaultValue: -180);
            }

            if (InputHelper.ReadYesNo("Enable campaign log?", true))
            {
                request.IsCampaignLogActive = true;
            }

            Console.WriteLine();
            ConsoleHelper.WriteInfo("Now let's add messages to this campaign");
            Console.WriteLine();

            request.Messages.AddRange(MessageBuilder.BuildMessagesInteractively(GetDefaultPhoneNumber()));

            return request;
        }

        public CampaignRequestOptions BuildCampaignOptions()
        {
            if (!InputHelper.ReadYesNo("Configure advanced campaign options?", false))
            {
                return new CampaignRequestOptions();
            }

            Console.WriteLine();
            ConsoleHelper.WriteInfo("Advanced Campaign Options");

            var options = new CampaignRequestOptions
            {
                RetryAttempt = InputHelper.ReadInt("Retry attempts", defaultValue: 1, min: 0, max: 5),
                MinBatchDelay = InputHelper.ReadInt("Min batch delay (ms)", defaultValue: 1000, min: 0),
                MaxBatchDelay = InputHelper.ReadInt("Max batch delay (ms)", defaultValue: 3000, min: 0),
                MinMsgInterval = InputHelper.ReadInt("Min message interval (ms)", defaultValue: 3000, min: 0),
                MaxMsgInterval = InputHelper.ReadInt("Max message interval (ms)", defaultValue: 9000, min: 0)
            };

            if (InputHelper.ReadYesNo("Set campaign time window?", false))
            {
                options.StartTime = InputHelper.ReadString("Start time (HH:mm)", false, "08:00");
                options.EndTime = InputHelper.ReadString("End time (HH:mm)", false, "18:00");
            }

            return options;
        }

        public MessageRequest BuildMessageRequest()
        {
            ConsoleHelper.WriteInfo("Building Message Request");
            Console.WriteLine();

            var request = new MessageRequest
            {
                WhatsappId = GetWhatsappId()
            };

            if (InputHelper.ReadYesNo("Add Channel?", false))
            {
                request.ChannelId = GetChannelId();
            }

            Console.WriteLine();
            request.Messages.AddRange(MessageBuilder.BuildMessagesInteractively(GetDefaultPhoneNumber()));

            return request;
        }

        public Guid GetWhatsappId()
        {
            var defaultGuid = TryParseGuid(_settings.TestDefaults.WhatsappId);
            return InputHelper.ReadGuid("WhatsApp ID", defaultGuid);
        }

        public Guid GetQueueId()
        {
            var defaultGuid = TryParseGuid(_settings.TestDefaults.QueueId);
            return InputHelper.ReadGuid("Queue ID", defaultGuid);
        }

        public Guid GetChannelId()
        {
            var defaultGuid = TryParseGuid(_settings.TestDefaults.ChannelId);
            return InputHelper.ReadGuid("Channel ID", defaultGuid);
        }

        public Guid GetUserId()
        {
            var defaultGuid = TryParseGuid(_settings.TestDefaults.UserId);
            return InputHelper.ReadGuid("User ID", defaultGuid);
        }

        public Guid GetCampaignId()
        {
            return InputHelper.ReadGuid("Campaign ID");
        }

        private string? GetDefaultPhoneNumber()
        {
            return string.IsNullOrWhiteSpace(_settings.TestDefaults.TestPhoneNumber)
                ? null
                : _settings.TestDefaults.TestPhoneNumber;
        }

        private static Guid? TryParseGuid(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return Guid.TryParse(value, out var guid) ? guid : null;
        }
    }
}
