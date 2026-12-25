#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    public sealed class PrototypeValidationResult
    {
        public string SpecId;
        public string ScenePath;
        public List<PrototypeValidationCheck> Checks = new();
        public List<string> NotRun = new() { "gameplay: movement, rolls, camera, lock-on, enemy navigation" };

        public bool Passed => Checks.All(check => check.Passed);
    }
}
#endif
