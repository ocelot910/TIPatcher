using TIPatcher.Loggers;
using TIPatcher.Patchers;

namespace TIPatcher.Hosts
{
    public sealed class ConsoleHost : IHost
    {
        private readonly ConsoleLogger _logger = new("[TIPatcher]", ConsoleColor.Cyan);


        public void Execute()
        {
            _logger.Log("Welcome to TIPatcher!");

            List<IPatcher> patchers = [new ActdataPatcher(_logger), new DocfwPatcher(_logger)];

            IPatcher[] eligible = [.. patchers.Where(p => p.IsEligible)];

            try
            {
                switch (eligible.Length)
                {
                    case 0:
                        _logger.Error("No available patches for your operating system!");

                        Wait();
                        return;
                    case 1:
                        {
                            IPatcher patcher = eligible[0];
                            _logger.WriteLines([$"Using option {patcher.Name}", patcher.Info]);
                            patcher.Patch();
                            Wait();
                            return;
                        }
                    case int no when no > 1:
                        _logger.Log($"There are {no} patching methods available:\n");
                        int index = _logger.Ask([.. eligible.Select(i => $"{i.Name}\n{i.Info}")]);

                        IPatcher selected = eligible[index];

                        _logger.Log($"Selected option: {selected.Name}");
                        selected.Patch();
                        Wait();
                        return;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Patching failed with error: {ex.Message}");
            }
            Wait();
        }

        private void Wait()
        {
            _logger.Log("Press any key to exit...");
            _logger.WaitForInput();
        }
    }
}
