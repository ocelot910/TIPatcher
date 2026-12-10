namespace TIPatcher.Patchers
{
    internal interface IPatcher
    {
        public string Name { get; }
        public string Info { get; }

        public bool IsEligible { get; }

        public bool Patch();
    }
}
