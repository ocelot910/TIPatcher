using System.Diagnostics;
using TIPatcher.Loggers;
using TIPatcher.Utils;

using static TIPatcher.Constants;

namespace TIPatcher.Patchers
{
    public class ActdataPatcher(ILogger logger) : IPatcher
    {
        public string Name => "Create actdata.properties file (recommended)";

        public string Info =>
            """
            - Generates a license that lasts until 2038.
            - Does not require admin privileges.
            """;

        public bool IsEligible => OperatingSystem.IsWindows();

        private static readonly string _actdataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Texas Instruments", TiName, "actdata");
        private const string _actdataName = "actdata.properties";

        public bool Patch()
        {
            logger.Log("Starting patch...");

            string machineName = Environment.MachineName;
            string userName = Environment.UserName;
            logger.Log("Creating license...");

            string licenseKey = KeygenUtils.GenerateToken(machineName, userName);
            logger.Log("License created.");

            logger.Log("Creating directory...");
            Directory.CreateDirectory(_actdataPath);
            logger.Log($"Directory created at {_actdataPath}.");

            logger.Log($"Creating {_actdataName}...");
            File.WriteAllText(Path.Combine(_actdataPath, _actdataName), licenseKey);
            logger.Log($"Created {_actdataName}.");

            logger.Info("Patching completed!");

            logger.Log($"Do you want to launch {TiName}? (y/n)");

            if (logger.Ask().Contains('y'))
            {
                string tiExePath = Path.Combine(TiPath, TiExeName);
                if (File.Exists(tiExePath))
                {
                    ProcessStartInfo info = new(tiExePath);

                    Process.Start(info);
                }
                else
                {
                    logger.Error("Executable does not exist!");
                    logger.Log("Do you want to open the download page for " + TiName + "? (y/n)");

                    if (logger.Ask().Contains('y'))
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo(TiUrl) { UseShellExecute = true });
                            logger.Log("Opened download page.");
                        }
                        catch
                        {
                            logger.Error("Failed to launch download page!");
                        }
                    }
                }
            }

            return true;
        }
    }
}
