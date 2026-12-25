using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Mono.Cecil;

namespace SoulsLike.Editor.Tests.Architecture
{
    // Opens the compiled production assemblies with Mono.Cecil. Blind spots, because the compiler leaves no type
    // token: inlined const fields and enum literals, nameof, and reflection by string.
    internal static class CompiledAssemblyReader
    {
        public static readonly Assembly[] PRODUCTION_ASSEMBLIES =
        {
            typeof(SoulsLike.Core.Model).Assembly,
            typeof(SoulsLike.Platform.Scenes.SceneModel).Assembly,
            typeof(SoulsLike.Gameplay.Combat.HealthModel).Assembly,
            typeof(SoulsLike.Ui.Base.BaseUi).Assembly,
            typeof(SoulsLike.Flow.CoreGameOrchestrator).Assembly,
            typeof(SoulsLike.Composition.EntityLifetimeScope).Assembly,
            typeof(SoulsLike.Gameplay.Characters.CharacterActionStateMachine).Assembly,
            // Third-party code only. A project type outside every module folder compiles here and fails as unmapped.
            Assembly.Load("Assembly-CSharp")
        };

        // Top-level type -> outermost types it names.
        public static Dictionary<string, HashSet<string>> ReadEdges()
        {
            Dictionary<string, HashSet<string>> edges = new(StringComparer.Ordinal);
            foreach (Assembly source in PRODUCTION_ASSEMBLIES)
            {
                using AssemblyDefinition assembly = Open(source);
                foreach (TypeDefinition type in assembly.MainModule.Types)
                {
                    HashSet<string> targets = new(StringComparer.Ordinal);
                    new TypeReferenceCollector(targets).AddTypeDefinition(type);
                    targets.Remove(type.FullName);
                    edges[type.FullName] = targets;
                }
            }

            return edges;
        }

        // Null for a type outside the production assemblies.
        public static Type FindProductionType(string fullName)
        {
            return PRODUCTION_ASSEMBLIES.Select(assembly => assembly.GetType(fullName)).FirstOrDefault(type => type != null);
        }

        public static AssemblyDefinition Open(Assembly assembly)
        {
            // Enum-typed attribute arguments need their own assembly resolved.
            DefaultAssemblyResolver resolver = new();
            foreach (string directory in AppDomain.CurrentDomain.GetAssemblies()
                         .Where(loaded => !loaded.IsDynamic && !string.IsNullOrEmpty(loaded.Location))
                         .Select(loaded => Path.GetDirectoryName(loaded.Location))
                         .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                resolver.AddSearchDirectory(directory);
            }

            return AssemblyDefinition.ReadAssembly(assembly.Location,
                new ReaderParameters { InMemory = true, AssemblyResolver = resolver });
        }

        public static IEnumerable<TypeDefinition> WithNested(TypeDefinition type)
        {
            return type.NestedTypes.SelectMany(WithNested).Prepend(type);
        }
    }
}
