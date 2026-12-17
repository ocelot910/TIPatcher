namespace TIPatcher.Loggers
{
    public class ConsoleLogger : ILogger
    {
        private readonly string _prefix = "";
        private readonly ConsoleColor _prefixColour = ConsoleColor.Cyan;

        public ConsoleLogger(string prefix, ConsoleColor prefixColour)
            => (_prefix, _prefixColour) = (prefix + " ", prefixColour);

        public ConsoleLogger() { }

        public string Ask()
        {
            WriteColour("> ", ConsoleColor.Green);
            return Console.ReadLine() ?? "";
        }

        public void Log(string message)
        {
            AddPrefix();

            Write(message);
        }

        public void Error(string message)
        {
            const string prefix = "[ERROR] ";
            AddPrefix();
            WriteColour(prefix, ConsoleColor.DarkRed);
            Write(message, prefix.Length);
        }

        public void Warning(string message)
        {
            const string prefix = "[WARNING] ";
            AddPrefix();
            WriteColour(prefix, ConsoleColor.Red);
            Write(message, prefix.Length);
        }
        public void Info(string message)
        {
            const string prefix = "[INFO] ";
            AddPrefix();
            WriteColour(prefix, ConsoleColor.Yellow);
            Write(message, prefix.Length);
        }

        public void WaitForInput()
        {
            Console.ReadKey();
        }

        private void AddPrefix()
        {
            if (_prefix.Length > 0)
            {
                WriteColour(_prefix, _prefixColour);
            }
        }

        private static void WriteColour(string message, ConsoleColor colour)
        {
            Console.ForegroundColor = colour;
            Console.Write(message);
            Console.ResetColor();
        }

        private void Write(string message, int prefixLength = 0, bool prefixPrinted = true)
        {
            int consoleWidth = Console.WindowWidth;
            int indent = _prefix.Length;

            int firstWidth = consoleWidth - (prefixPrinted ? indent + prefixLength : 0) - 1;
            int restWidth = consoleWidth - indent - 1;

            firstWidth = Math.Max(1, firstWidth);
            restWidth = Math.Max(1, restWidth);

            bool firstPhysicalLine = true;

            foreach (string raw in message.Replace("\r\n", "\n").Split('\n'))
            {
                string text = raw.TrimEnd('\r');

                foreach (string line in WrapLine(text, firstPhysicalLine ? firstWidth : restWidth, restWidth))
                {
                    if (firstPhysicalLine)
                    {
                        Console.WriteLine(line);
                        firstPhysicalLine = false;
                    }
                    else
                    {
                        Console.WriteLine(line.PadLeft(indent + line.Length));
                    }
                }
            }
        }

        private static List<string> WrapLine(string text, int firstWidth, int restWidth)
        {
            List<string> lines = [];
            int i = 0;
            int width = firstWidth;

            while (i < text.Length)
            {
                int remaining = text.Length - i;

                if (remaining <= width)
                {
                    lines.Add(text[i..]);
                    break;
                }

                int limit = i + width;
                int breakAt = text.LastIndexOf(' ', limit, width + 1);

                if (breakAt > i)
                {
                    lines.Add(text[i..breakAt]);
                    i = breakAt + 1;
                    while (i < text.Length && text[i] == ' ') i++;
                }
                else
                {
                    lines.Add(text[i..(i + width)]);
                    i += width;
                }

                width = restWidth;
            }

            if (lines.Count == 0) lines.Add("");
            return lines;
        }

        public void WriteLines(string[] lines)
        {
            lines = [.. lines.SelectMany(l => l.Split('\n'))];

            AddPrefix();


            bool first = true;

            foreach (string line in lines)
            {
                if (first)
                {
                    Write(line);
                    first = false;
                }
                else
                {
                    Write(line.PadLeft(_prefix.Length + line.Length), prefixPrinted: false);
                }
            }
        }

        public int Ask(IList<string> args)
        {
            int counter = 0;
            if (args.Count == 0)
            {
                return -1;
            }

            string[] lines = [.. args.Select(e => $"{++counter}) {e}\n")];

            while (true)
            {
                AddPrefix();
                WriteColour("Options:\n", ConsoleColor.Blue);

                WriteLines(lines);

                AddPrefix();

                List<int> options = [];
                for (int i = 0; i < args.Count; i++)
                {
                    options.Add(i + 1);
                }

                Console.WriteLine($"Select an option: ({string.Join(", ", options)})");

                {
                    if (int.TryParse(Ask(), out int i)
                    && (i - 1) >= 0 && (i - 1) < args.Count)
                    {
                        return i - 1;
                    }
                }
                Error($"Invalid option! Valid options are ({string.Join(", ", options)})\n");
            }
        }

        public bool Confirm(string message)
        {
            Log(message + " (y/n)");
            return Ask().Contains('y');
        }
    }
}
