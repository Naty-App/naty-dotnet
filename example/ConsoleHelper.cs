using System.Text.Json;

namespace Naty.Example.Cli
{
    public static class ConsoleHelper
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            IndentSize = 2,
            WriteIndented = true
        };

        public static void WriteHeader(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('═', 60));
            Console.WriteLine($"  {title}");
            Console.WriteLine(new string('═', 60));
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void WriteSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ {message}");
            Console.ResetColor();
        }

        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ {message}");
            Console.ResetColor();
        }

        public static void WriteWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠ {message}");
            Console.ResetColor();
        }

        public static void WriteInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"ℹ {message}");
            Console.ResetColor();
        }

        public static void WriteSeparator()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('─', 60));
            Console.ResetColor();
        }

        public static void WriteJson(object obj)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(JsonSerializer.Serialize(obj, JsonOptions));
            Console.ResetColor();
        }

        public static void WriteTable<T>(IEnumerable<T> items, params (string Header, Func<T, string> Selector)[] columns)
        {
            var itemsList = items.ToList();
            if (!itemsList.Any())
            {
                WriteWarning("No items to display");
                return;
            }

            // Calculate column widths
            var widths = columns.Select((col, i) =>
                Math.Max(col.Header.Length, itemsList.Max(item => col.Selector(item)?.Length ?? 0))
            ).ToArray();

            // Header
            Console.ForegroundColor = ConsoleColor.Cyan;
            for (int i = 0; i < columns.Length; i++)
            {
                Console.Write($"│ {columns[i].Header.PadRight(widths[i])} ");
            }
            Console.WriteLine("│");

            // Separator
            Console.ForegroundColor = ConsoleColor.DarkGray;
            for (int i = 0; i < columns.Length; i++)
            {
                Console.Write($"├─{new string('─', widths[i])}─");
            }
            Console.WriteLine("┤");

            // Rows
            Console.ForegroundColor = ConsoleColor.White;
            foreach (var item in itemsList)
            {
                for (int i = 0; i < columns.Length; i++)
                {
                    var value = columns[i].Selector(item) ?? string.Empty;
                    Console.Write($"│ {value.PadRight(widths[i])} ");
                }
                Console.WriteLine("│");
            }

            Console.ResetColor();
        }

        public static void WaitForKey(string message = "\nPress any key to continue...")
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(message);
            Console.ResetColor();
            Console.ReadKey(true);
        }

        public static void ShowAppHeader()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
╔═══════════════════════════════════════════════════════════╗
║                                                           ║
║          _   _       _           ____ _     ___           ║
║         | \ | | __ _| |_ _   _  / ___| |   |_ _|          ║
║         |  \| |/ _` | __| | | || |   | |    | |           ║
║         | |\  | (_| | |_| |_| || |___| |___ | |           ║
║         |_| \_|\__,_|\__|\__, (_)____|_____|___|          ║
║                          |___/                            ║
║                                                           ║
║                    Testing Console                        ║
║                     Version 2.0.0                         ║
║                                                           ║
╚═══════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
