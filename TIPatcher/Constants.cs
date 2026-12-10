namespace TIPatcher
{
    public static class Constants
    {
        public const string TiUrl = "https://education.ti.com/en/software/details/en/36BE84F974E940C78502AA47492887AB/ti-nspirecxcas_pc_full";

        public static string TiPath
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
                        "TI-Nspire CX CAS Student Software");
                }
                // assume Windows
                return Path.Combine("C:", "Program Files", "TI Education", "TI-Nspire CX CAS Student Software", TiExeName);
            }
        }

        public readonly static string LibPath = Path.Combine(TiPath, "lib");
        public const string TiName = "TI-Nspire CX CAS Student Software";
        public const string TiExeName = TiName + ".exe";


    }
}
