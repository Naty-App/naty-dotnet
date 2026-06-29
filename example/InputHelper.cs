namespace Naty.Example.Cli
{
    public static class InputHelper
    {
        public static string ReadString(string prompt, bool required = true, string? defaultValue = null)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                if (defaultValue != null)
                {
                    Console.Write($"{prompt} [{defaultValue}]: ");
                }
                else
                {
                    Console.Write($"{prompt}: ");
                }
                Console.ResetColor();

                var input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input) && defaultValue != null)
                {
                    return defaultValue;
                }

                if (string.IsNullOrWhiteSpace(input) && required)
                {
                    ConsoleHelper.WriteError("This field is required. Please try again.");
                    continue;
                }

                return input ?? string.Empty;
            }
        }

        public static Guid ReadGuid(string prompt, Guid? defaultValue = null)
        {
            while (true)
            {
                var input = defaultValue.HasValue
                    ? ReadString(prompt, false, defaultValue.Value.ToString())
                    : ReadString(prompt, true);

                if (Guid.TryParse(input, out var guid))
                {
                    return guid;
                }

                ConsoleHelper.WriteError("Invalid GUID format. Please try again.");
            }
        }

        public static int ReadInt(string prompt, int? defaultValue = null, int? min = null, int? max = null)
        {
            while (true)
            {
                var input = defaultValue.HasValue
                    ? ReadString(prompt, false, defaultValue.Value.ToString())
                    : ReadString(prompt, true);

                if (!int.TryParse(input, out var value))
                {
                    ConsoleHelper.WriteError("Invalid integer format. Please try again.");
                    continue;
                }

                if (min.HasValue && value < min.Value)
                {
                    ConsoleHelper.WriteError($"Value must be at least {min.Value}");
                    continue;
                }

                if (max.HasValue && value > max.Value)
                {
                    ConsoleHelper.WriteError($"Value must be at most {max.Value}");
                    continue;
                }

                return value;
            }
        }

        public static DateTime ReadDateTime(string prompt, DateTime? defaultValue = null)
        {
            while (true)
            {
                var input = defaultValue.HasValue
                    ? ReadString(prompt, false, defaultValue.Value.ToString("yyyy-MM-dd HH:mm:ss"))
                    : ReadString(prompt, true);

                if (DateTime.TryParse(input, out var dateTime))
                {
                    return dateTime;
                }

                ConsoleHelper.WriteError("Invalid date/time format. Use: yyyy-MM-dd HH:mm:ss");
            }
        }

        public static bool ReadYesNo(string prompt, bool defaultValue = false)
        {
            var defaultText = defaultValue ? "Y/n" : "y/N";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{prompt} [{defaultText}]: ");
            Console.ResetColor();

            var input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(input))
            {
                return defaultValue;
            }

            return input == "y" || input == "yes" || input == "s" || input == "sim";
        }

        public static string ReadFilePath(string prompt, bool mustExist = true)
        {
            while (true)
            {
                var path = ReadString(prompt, true);

                if (!mustExist)
                {
                    return path;
                }

                if (File.Exists(path))
                {
                    return path;
                }

                ConsoleHelper.WriteError($"File not found: {path}");
                if (!ReadYesNo("Try again?", true))
                {
                    throw new OperationCanceledException("File selection cancelled by user");
                }
            }
        }

        public static T ReadEnum<T>(string prompt) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();

            Console.WriteLine();
            ConsoleHelper.WriteInfo($"{prompt}:");
            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {values[i]}");
            }

            while (true)
            {
                var choice = ReadInt("Select option", min: 1, max: values.Length);
                return values[choice - 1];
            }
        }
    }
}
