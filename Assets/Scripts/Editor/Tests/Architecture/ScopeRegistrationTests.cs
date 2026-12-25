using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using NUnit.Framework;
using SoulsLike.Composition;
using UnityEditor;
using UnityEngine;
using SoulsLike.Gameplay.Enemy;
using VContainer.Unity;

namespace SoulsLike.Editor.Tests.Architecture
{
    // Characterization of the composition root (refactor wave W0-c): what each scope registers, in which order and
    // under which contracts, and that the actor prefabs carry every component their scope looks up. Names are written
    // without namespaces, so folder and namespace moves keep the snapshot unchanged.
    public sealed class ScopeRegistrationTests
    {
        private const string SNAPSHOT_PATH = "Assets/Scripts/Editor/Tests/Architecture/ScopeRegistrations.txt";
        private const string CURRENT_PATH = "Logs/DependencyCheck/ScopeRegistrations.current.txt";
        private const string CHARACTER_PREFAB_PATH = "Assets/Prefabs/Models/Character/Character.prefab";
        private const string ENEMY_CATALOG_PATH = "Assets/Settings/Data/Enemy/EnemyCatalog.asset";

        private AssemblyDefinition _assembly;

        [OneTimeSetUp]
        public void OpenAssembly()
        {
            _assembly = CompiledAssemblyReader.Open(typeof(EntityLifetimeScope).Assembly);
        }

        [OneTimeTearDown]
        public void CloseAssembly()
        {
            _assembly.Dispose();
        }

        [Test]
        public void ScopeRegistrations_MatchSnapshot()
        {
            List<string> current = new();
            foreach (Type scope in TypeCache.GetTypesDerivedFrom<LifetimeScope>()
                         .Where(type => type.Assembly == typeof(EntityLifetimeScope).Assembly && !type.IsAbstract)
                         .OrderBy(type => type.Name, StringComparer.Ordinal))
            {
                current.Add($"[{scope.Name}]");
                current.AddRange(Read(scope).Select(Describe));
            }

            Directory.CreateDirectory(Path.GetDirectoryName(CURRENT_PATH));
            File.WriteAllLines(CURRENT_PATH, current);

            Assert.That(current, Is.EqualTo(File.ReadAllLines(SNAPSHOT_PATH)),
                $"Scope registrations changed. If intended, copy {CURRENT_PATH} over the snapshot.");
        }

        [Test]
        public void CharacterPrefab_HasEveryComponentItsScopeLooksUp()
        {
            AssertWiring(AssetDatabase.LoadAssetAtPath<GameObject>(CHARACTER_PREFAB_PATH), typeof(CharacterScopeInstaller));
        }

        [Test]
        public void EnemyPrefabs_HaveEveryComponentTheirScopeLooksUp()
        {
            EnemyCatalog catalog = AssetDatabase.LoadAssetAtPath<EnemyCatalog>(ENEMY_CATALOG_PATH);
            foreach (EnemyActor prefab in catalog.Definitions.Select(entry => entry.Value.EnemyPrefab).Distinct())
            {
                // EnemyScopeInstaller registers the activation trigger only when the prefab has one.
                AssertWiring(prefab.gameObject, typeof(EnemyScopeInstaller), typeof(EnemyActivationTrigger));
            }
        }

        private void AssertWiring(GameObject prefab, Type scope, params Type[] optional)
        {
            Type[] required = Read(scope)
                .Where(registration => registration.Method == nameof(ContainerBuilderUnityExtensions.RegisterComponentInHierarchy))
                .Select(registration => CompiledAssemblyReader.FindProductionType(registration.TypeFullName))
                .Except(optional)
                .ToArray();

            Assert.That(required, Is.Not.Empty);
            Assert.That(required.Where(type => prefab.GetComponentInChildren(type, true) == null), Is.Empty,
                $"{prefab.name} lacks components that {scope.Name} registers.");
            Assert.That(prefab.GetComponentsInChildren<Transform>(true)
                    .Where(child => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject) > 0)
                    .Select(child => child.name),
                Is.Empty, $"{prefab.name} has missing scripts.");
        }

        private List<ScopeRegistration> Read(Type scope)
        {
            return ScopeRegistrationReader.Read(_assembly.MainModule.GetType(scope.FullName));
        }

        private static string Describe(ScopeRegistration registration)
        {
            string line = registration.Method;
            if (registration.TypeFullName != null)
                line += $"<{registration.TypeFullName.Split('.', '/').Last()}>";
            if (registration.Lifetime != null)
                line += $"({registration.Lifetime})";
            line += string.Concat(registration.Contracts.Select(contract => " " + contract));

            Type type = registration.TypeFullName == null ? null : CompiledAssemblyReader.FindProductionType(registration.TypeFullName);
            string[] entryPoints = type == null
                ? Array.Empty<string>()
                : type.GetInterfaces().Where(contract => contract.Namespace == typeof(IInitializable).Namespace)
                    .Select(contract => contract.Name).OrderBy(name => name, StringComparer.Ordinal).ToArray();
            return entryPoints.Length == 0 ? line : $"{line} | {string.Join(" ", entryPoints)}";
        }
    }
}
