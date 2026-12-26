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
            - Works on:
                * TI-Nspire CX Student Software
                * TI-Nspire CX CAS Student Software
                * TI-Nspire CX Teacher Software
            - Does not work on:
                * TI-Nspire CX CAS Teacher Software
            """;

        public bool IsEligible => OperatingSystem.IsWindows();

        private const string _actdataName = "actdata.properties";

        public bool Patch()
        {
            TiModel[] eligible = [.. TiModels.Where(m => Path.Exists(m.TiPath) && m.SupportedMethods.HasFlag(TiModel.Method.Actdata))];


            if (eligible.Length == 0)
            {
                logger.Error("TI Student/Teacher software not installed, or patching method does not work for the installed software!");
                return false;
            }

            foreach (TiModel model in eligible)
            {
                logger.Info($"Starting patch for {model.TiName}...");

                string machineName = Environment.MachineName;
                string userName = Environment.UserName;


                logger.Log("Creating license...");

                string licenseKey = KeygenUtils.GenerateToken(machineName, userName, model.TiClaimName);
                logger.Log("License created.");

                logger.Log("Creating directory...");
                Directory.CreateDirectory(model.TiActDataPath);
                logger.Log($"Directory created at {model.TiActDataPath}.");

                logger.Log($"Creating {_actdataName}...");
                File.WriteAllText(Path.Join(model.TiActDataPath, _actdataName), licenseKey);
                logger.Log($"Created {_actdataName}.");

                logger.Info("Patching completed!");


                if (logger.Confirm($"Do you want to launch {model.TiName}?"))
                {
                    string tiExePath = Path.Join(model.TiPath, model.TiExeName);
                    if (File.Exists(tiExePath))
                    {
                        ProcessStartInfo info = new(tiExePath);

                        Process.Start(info);
                    }
                }
            }

            return true;
        }
    }
}
