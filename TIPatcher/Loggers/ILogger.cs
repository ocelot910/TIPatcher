namespace TIPatcher.Loggers
{
    public interface ILogger
    {
        void Log(string message);
        void Error(string message);
        void Warning(string message);
        void Info(string message);
        void WriteLines(string[] lines);
        void WaitForInput();
        string Ask();
        int Ask(IList<string> args);
        bool Confirm(string message);
    }
}
