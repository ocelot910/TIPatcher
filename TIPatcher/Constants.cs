namespace TIPatcher
{
    public static class Constants
    {
        public const string TiUrl = "https://education.ti.com/en/software/details/en/36BE84F974E940C78502AA47492887AB/ti-nspirecxcas_pc_full";

        public static readonly TiModel[] TiModels = [
            new("TI-Nspire CX CAS Student Software")
            { // combine using |, not &, as the latter is AND, and since flags are unique, it will end up being zeroed out (e.g. 0001 and 0010 -> 0000)
                SupportedMethods = TiModel.Method.Actdata | TiModel.Method.Docfw
            },
            new ("TI-Nspire CX Student Software")
            {
                SupportedMethods = TiModel.Method.Actdata | TiModel.Method.Docfw
            },
            new ("TI-Nspire CX Premium Teacher Software")
            {
                SupportedMethods = TiModel.Method.Actdata | TiModel.Method.Docfw
            },
            new ("TI-Nspire CX CAS Premium Teacher Software")
            {
                SupportedMethods = TiModel.Method.Docfw
            }
            ];
    }

    public class TiModel(string tiName)
    {
        public string TiName { get; } = tiName;
        public string TiExeName => TiName + ".exe";
        public string TiClaimName => (TiName.Length > 9) ? TiName[..^9].Replace(' ', '_') : TiName;
        public string TiActDataPath => Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Texas Instruments", TiName, "actdata");

        public string TiPath
        {
            get
            {
                if (OperatingSystem.IsLinux())
                {
                    return Path.Join(
                        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                        ".wine",
                        "drive_c",
                        "Program Files",
                        "TI Education",
                        TiName);
                }
                // assume Windows
                return Path.Join("C:", "Program Files", "TI Education", TiName);
            }
        }

        public string TiLibPath => Path.Join(TiPath, "lib");

        public Method SupportedMethods { init; get; }

        [Flags]
        public enum Method
        {
            None = 0,
            Actdata = 1 << 0,
            Docfw = 1 << 1
        }
    }
}
