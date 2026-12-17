namespace TIPatcher
{
    public static class Constants
    {
        public const string TiUrl = "https://education.ti.com/en/software/details/en/36BE84F974E940C78502AA47492887AB/ti-nspirecxcas_pc_full";

        public readonly static string[] TiNames = ["TI-Nspire CX CAS Student Software", "TI-Nspire CX Student Software", "TI-Nspire CX Premium Teacher Software", "TI-Nspire CX CAS Premium Teacher Software"];

        public static readonly TiModel[] TiModels = [.. TiNames.Select(n => new TiModel(n))];
    }

    public class TiModel(string tiName)
    {
        public string TiName { get; } = tiName;
        public string TiExeName => TiName + ".exe";
        public string TiClaimName => (TiName.Length > 9) ? TiName[..^9].Replace(' ', '_') : TiName;

        public string TiPath
        {
            get
            {
                if (OperatingSystem.IsLinux())
                {
                    return Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                        ".wine",
                        "drive_c",
                        "Program Files",
                        "TI Education",
                        TiName);
                }
                // assume Windows
                return Path.Combine("C:", "Program Files", "TI Education", TiName);
            }
        }

        public string LibPath => Path.Combine(TiPath, "lib");
    }
}
