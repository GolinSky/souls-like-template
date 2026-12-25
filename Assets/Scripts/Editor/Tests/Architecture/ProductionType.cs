namespace SoulsLike.Editor.Tests.Architecture
{
    // A top-level compiled type with its target module ("Gameplay/Combat", "Ui/Inventory", "External" for
    // third-party code). Layer is the first module segment.
    internal sealed class ProductionType
    {
        public const string EXTERNAL_MODULE = "External";

        public ProductionType(string fullName, string filePath, string module, bool isModel)
        {
            FullName = fullName;
            FilePath = filePath;
            Module = module;
            IsModel = isModel;
        }

        public string FullName { get; }
        public string FilePath { get; }
        public string Module { get; }
        public bool IsModel { get; }

        public bool IsExternal => Module == EXTERNAL_MODULE;
        public string Layer => Module.Split('/')[0];
    }
}
