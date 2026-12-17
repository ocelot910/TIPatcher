using System.Collections.ObjectModel;

namespace TIPatcher.Loggers
{
    public class TuiLogger(ObservableCollection<string> lines) : ILogger
    {
        public string Ask()
        {
            throw new NotImplementedException();
        }

        public int Ask(IList<string> args)
        {
            throw new NotImplementedException();
        }

        public bool Confirm(string message)
        {
            throw new NotImplementedException();
        }

        public void Error(string message)
        {
            throw new NotImplementedException();
        }

        public void Info(string message)
        {
            throw new NotImplementedException();
        }

        public void Log(string message)
        {
            throw new NotImplementedException();
        }

        public void WaitForInput()
        {
            throw new NotImplementedException();
        }

        public void Warning(string message)
        {
            throw new NotImplementedException();
        }

        public void WriteLines(string[] lines)
        {
            throw new NotImplementedException();
        }
    }
}
