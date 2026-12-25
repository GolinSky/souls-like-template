#if UNITY_EDITOR
using System.Collections.Generic;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    public sealed class PrototypeValidationCheck
    {
        public string Name;
        public List<string> Failures = new();

        public bool Passed => Failures.Count == 0;
    }
}
#endif
