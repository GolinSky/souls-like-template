using System;
using System.Collections.Generic;

namespace SoulsLike.Editor.Tests.Architecture
{
    // The module rules of the vault plan "Clean Architecture Refactor Waves":
    //   R1 Core names no other project module.
    //   R2 Only Composition names a Composition type.
    //   R3 Gameplay names no Ui, Flow, Platform/Save or Platform/Storage type.
    //   R4 Platform names no Ui, Flow or Gameplay type.
    //   R5 Only Composition and Flow name a Flow type.
    //   R6 Outside Composition, VContainer appears only as entry-point interfaces and [Inject].
    //   R7 Types deriving Model name no UnityEngine type.
    internal static class DependencyRules
    {
        public static readonly string[] ALL_RULES = { "R1", "R2", "R3", "R4", "R5", "R6", "R7" };

        private const string CORE = "Core";
        private const string COMPOSITION = "Composition";
        private const string FLOW = "Flow";
        private const string GAMEPLAY = "Gameplay";
        private const string UI = "Ui";
        private const string PLATFORM = "Platform";

        private static readonly HashSet<string> ALLOWED_VCONTAINER_TYPES = new()
        {
            "VContainer.InjectAttribute",
            "VContainer.Unity.IInitializable", "VContainer.Unity.IPostInitializable",
            "VContainer.Unity.IStartable", "VContainer.Unity.IAsyncStartable", "VContainer.Unity.IPostStartable",
            "VContainer.Unity.IFixedTickable", "VContainer.Unity.IPostFixedTickable",
            "VContainer.Unity.ITickable", "VContainer.Unity.IPostTickable",
            "VContainer.Unity.ILateTickable", "VContainer.Unity.IPostLateTickable"
        };

        public static List<DependencyViolation> Check(Dictionary<string, HashSet<string>> edges, ModuleMap map)
        {
            List<DependencyViolation> violations = new();
            foreach (KeyValuePair<string, HashSet<string>> edge in edges)
            {
                if (!map.TryGet(edge.Key, out ProductionType source) || source.IsExternal)
                    continue;

                foreach (string to in edge.Value)
                {
                    bool isProject = map.TryGet(to, out ProductionType target) && !target.IsExternal;
                    List<string> rules = isProject ? CheckProjectEdge(source, target) : CheckLibraryEdge(source, to);
                    if (rules.Count > 0)
                        violations.Add(new DependencyViolation(source.FullName, to, source.Module,
                            isProject ? target.Module : to.Split('.')[0], rules));
                }
            }

            violations.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return violations;
        }

        private static List<string> CheckProjectEdge(ProductionType source, ProductionType target)
        {
            List<string> rules = new();
            string from = source.Layer;
            string to = target.Layer;
            if (from == CORE && to != CORE)
                rules.Add("R1");
            if (to == COMPOSITION && from != COMPOSITION)
                rules.Add("R2");
            if (from == GAMEPLAY && (to == UI || to == FLOW || target.Module is "Platform/Save" or "Platform/Storage"))
                rules.Add("R3");
            if (from == PLATFORM && to is UI or FLOW or GAMEPLAY)
                rules.Add("R4");
            if (to == FLOW && from != FLOW && from != COMPOSITION)
                rules.Add("R5");
            return rules;
        }

        private static List<string> CheckLibraryEdge(ProductionType source, string to)
        {
            List<string> rules = new();
            if (to.StartsWith("VContainer.", StringComparison.Ordinal) && source.Layer != COMPOSITION
                && !ALLOWED_VCONTAINER_TYPES.Contains(to))
                rules.Add("R6");
            if (to.StartsWith("UnityEngine.", StringComparison.Ordinal) && source.IsModel)
                rules.Add("R7");
            return rules;
        }
    }
}
