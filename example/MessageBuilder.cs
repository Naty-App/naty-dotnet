using Naty.Core.Interfaces;
using Naty.Core.Models;

namespace Naty.Example.Cli
{
    public class MessageBuilder
    {
        public static List<INatyMessage> BuildMessagesInteractively(string? defaultPhoneNumber = null)
        {
            var messages = new List<INatyMessage>();

            ConsoleHelper.WriteInfo("Let's build your messages. You can add multiple messages.");
            Console.WriteLine();

            do
            {
                var messageType = SelectMessageType();
                var message = messageType switch
                {
                    MessageType.Text => BuildTextMessage(defaultPhoneNumber),
                    MessageType.Image => BuildImageMessage(defaultPhoneNumber),
                    MessageType.Audio => BuildAudioMessage(defaultPhoneNumber),
                    MessageType.Document => BuildDocumentMessage(defaultPhoneNumber),
                    _ => throw new ArgumentException("Invalid message type")
                };

                messages.Add(message);
                ConsoleHelper.WriteSuccess($"Message #{messages.Count} added successfully!");
                Console.WriteLine();

                if (!InputHelper.ReadYesNo("Add another message?", false))
                {
                    break;
                }
                Console.WriteLine();

            } while (true);

            return messages;
        }

        private static MessageType SelectMessageType()
        {
            ConsoleHelper.WriteInfo("Select message type:");
            Console.WriteLine("  1. Text");
            Console.WriteLine("  2. Image");
            Console.WriteLine("  3. Audio");
            Console.WriteLine("  4. Document");

            var choice = InputHelper.ReadInt("Message type", min: 1, max: 4);
            return (MessageType)(choice - 1);
        }

        private static INatyMessage BuildTextMessage(string? defaultPhoneNumber)
        {
            var number = InputHelper.ReadString("Phone number", true, defaultPhoneNumber);
            var text = InputHelper.ReadString("Message text", true);
            var addIntegrationId = InputHelper.ReadYesNo("Add integration ID?", false);

            var message = new TextMessage
            {
                Number = number,
                Message = text
            };

            if (addIntegrationId)
            {
                message.IntegrationId = InputHelper.ReadString("Integration ID", false, Guid.NewGuid().ToString());
            }

            return message;
        }

        private static INatyMessage BuildImageMessage(string? defaultPhoneNumber)
        {
            var number = InputHelper.ReadString("Phone number", true, defaultPhoneNumber);
            var filePath = InputHelper.ReadFilePath("Image file path", mustExist: true);
            var caption = InputHelper.ReadString("Caption (optional)", false);

            var message = new ImageMessage
            {
                Number = number,
                Media = MediaInfo.LoadFromFile(filePath)
            };

            if (!string.IsNullOrWhiteSpace(caption))
            {
                message.Message = caption;
            }

            return message;
        }

        private static INatyMessage BuildAudioMessage(string? defaultPhoneNumber)
        {
            var number = InputHelper.ReadString("Phone number", true, defaultPhoneNumber);
            var filePath = InputHelper.ReadFilePath("Audio file path", mustExist: true);

            return new AudioMessage
            {
                Number = number,
                Media = MediaInfo.LoadFromFile(filePath)
            };
        }

        private static INatyMessage BuildDocumentMessage(string? defaultPhoneNumber)
        {
            var number = InputHelper.ReadString("Phone number", true, defaultPhoneNumber);
            var filePath = InputHelper.ReadFilePath("Document file path", mustExist: true);
            var caption = InputHelper.ReadString("Caption (optional)", false);

            var message = new DocumentMessage
            {
                Number = number,
                Media = MediaInfo.LoadFromFile(filePath)
            };

            if (!string.IsNullOrWhiteSpace(caption))
            {
                message.Message = caption;
            }

            return message;
        }

        private enum MessageType
        {
            Text,
            Image,
            Audio,
            Document
        }
    }
}
