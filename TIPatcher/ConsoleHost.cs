using TIPatcher.Loggers;
using TIPatcher.Patchers;

namespace TIPatcher
{
    public class ConsoleHost(ILogger logger)
    {
        public bool Execute()
        {
            List<IPatcher> patchers = [new ActdataPatcher(logger), new DocfwPatcher(logger)];

            IPatcher[] eligible = [.. patchers.Where(p => p.IsEligible)];

            try
            {
                switch (eligible.Length)
                {
                    case 0:
                        logger.Error("No available patches for your operating system!");
                        return false;
                    case 1:
                        {
                            IPatcher patcher = eligible[0];
                            logger.WriteLines([$"Using option {patcher.Name}", patcher.Info]);
                            return patcher.Patch();
                        }
                    case int no when no > 1:
                        logger.Log($"There are {no} options you can pick:\n");

                        int counter = 0;

                        Dictionary<int, IPatcher> options = eligible.ToDictionary(p => ++counter);

                        foreach (var (i, p) in options)
                        {
                            logger.WriteLines([$"[Option {i}]: {p.Name}", p.Info, ""]);
                        }

                        while (true)
                        {
                            logger.Log($"Pick an option ({string.Join(", ", options.Select((i, k) => i.Key))}): ");

                            string input = logger.Ask();

                            if (int.TryParse(input, out int n) && options.TryGetValue(n, out var patcher))
                            {
                                logger.Log($"Selected option {n}: {patcher.Name}");
                                return patcher.Patch();
                            }
                            else
                            {
                                logger.Error("Invalid option!");
                            }
                        }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Patching failed with error: {ex.Message}");
            }


            return false;
        }
    }
}
