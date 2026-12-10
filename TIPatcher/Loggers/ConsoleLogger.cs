namespace TIPatcher.Loggers
{
    public class ConsoleLogger : ILogger
    {
        private readonly string _prefix = "";
        private readonly ConsoleColor _prefixColour = ConsoleColor.Cyan;

        public ConsoleLogger(string prefix, ConsoleColor prefixColour)
            => (_prefix, _prefixColour) = (prefix, prefixColour);

        public ConsoleLogger() { }

        public string Ask()
        {
            WriteColour("> ", ConsoleColor.Green);
            return Console.ReadLine() ?? "";
        }

        public void Log(string message)
        {
            AddPrefix();
            Console.WriteLine(message);
        }

        public void Error(string message)
        {
            AddPrefix();
            WriteColour("[ERROR] ", ConsoleColor.DarkRed);
            Console.WriteLine(message);
        }

        public void Warning(string message)
        {
            AddPrefix();
            WriteColour("[WARNING] ", ConsoleColor.Red);
            Console.WriteLine(message);
        }
        public void Info(string message)
        {
            AddPrefix();
            WriteColour("[INFO] ", ConsoleColor.Yellow);
            Console.WriteLine(message);
        }

        public void WaitForInput()
        {
            Console.ReadKey();
        }

        private void AddPrefix()
        {
            if (_prefix.Length > 0)
            {
                WriteColour(_prefix.PadRight(_prefix.Length + 1), _prefixColour);
            }
        }

        private static void WriteColour(string message, ConsoleColor colour)
        {
            Console.ForegroundColor = colour;
            Console.Write(message);
            Console.ResetColor();
        }

        public void WriteLines(string[] lines)
        {
            lines = lines.SelectMany(l => l.Split('\n')).ToArray();
            AddPrefix();

            bool pad = false;
            foreach (string line in lines)
            {
                int padLength = pad ? _prefix.Length + line.Length + 1 : 0;
                pad = true;
                Console.WriteLine(line.PadLeft(padLength));
            }
        }
    }
}
