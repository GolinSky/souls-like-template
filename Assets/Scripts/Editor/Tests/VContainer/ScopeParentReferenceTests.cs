using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SoulsLike.Composition;
using UnityEditor;
using VContainer.Unity;

namespace SoulsLike.Editor.Tests.DependencyInjection
{
    // A scope stores its parent's full type name as text. VContainer ignores a name it cannot find, falls back to the
    // root scope, and clears the name when the asset is saved. The tests read the YAML, because loading the asset
    // already hides a stale name.
    public sealed class ScopeParentReferenceTests
    {
        private const string ASSETS_PATH = "Assets";
        private const string THIRD_PARTY_PATH = "Assets/ThirdParty/";

        private static readonly Regex PARENT_NAME = new(
            @"(?:parentReference:\r?\n +TypeName:|propertyPath: parentReference\.TypeName\r?\n +value:) *(?<parent>[^\r\n]*)");
        private static readonly Regex SCRIPT_GUID = new(@"m_Script: \{fileID: 11500000, guid: (?<guid>[0-9a-f]+)");

        [Test]
        public void EveryParentName_ResolvesToAScope()
        {
            List<string> unresolved = new();
            int found = 0;
            foreach (string path in FindPrefabsAndScenes())
            {
                foreach (Match match in PARENT_NAME.Matches(File.ReadAllText(path)))
                {
                    found++;
                    string parent = match.Groups["parent"].Value;
                    if (parent.Length > 0 && FindScope(parent) == null)
                        unresolved.Add($"{path}: {parent}");
                }
            }

            Assert.That(found, Is.GreaterThan(0));
            Assert.That(unresolved, Is.Empty, "Update parentReference.TypeName after renaming or moving a scope.");
        }

        [TestCase("Assets/Prefabs/View/VContainer/MainMenuScope.prefab", typeof(MainMenuScope), typeof(SharedSceneScope))]
        [TestCase("Assets/Prefabs/View/VContainer/CoreScope.prefab", typeof(CoreScope), typeof(MainMenuScope))]
        [TestCase("Assets/Scenes/DefaultLocation/DefaultLocation.unity", typeof(CoreScope), typeof(SharedSceneScope))]
        [TestCase("Assets/Sandbox/Scenes/WorkShop/WorkShop.unity", typeof(CoreScope), typeof(SharedSceneScope))]
        [TestCase("Assets/Sandbox/Scenes/ElevatorDemo/ElevatorDemo.unity", typeof(CoreScope), typeof(SharedSceneScope))]
        public void Scope_HasItsParent(string path, Type scope, Type parent)
        {
            string[] parents = File.ReadAllText(path)
                .Split("--- !u!")
                .Where(yamlObject => IsScope(yamlObject, scope))
                .Select(yamlObject => PARENT_NAME.Match(yamlObject).Groups["parent"].Value)
                .ToArray();

            Assert.That(parents, Is.EqualTo(new[] { parent.FullName }));
        }

        private static IEnumerable<string> FindPrefabsAndScenes()
        {
            return Directory.EnumerateFiles(ASSETS_PATH, "*", SearchOption.AllDirectories)
                .Select(path => path.Replace('\\', '/'))
                .Where(path => path.EndsWith(".prefab") || path.EndsWith(".unity"))
                .Where(path => !path.StartsWith(THIRD_PARTY_PATH));
        }

        private static Type FindScope(string fullName)
        {
            return TypeCache.GetTypesDerivedFrom<LifetimeScope>().FirstOrDefault(type => type.FullName == fullName);
        }

        private static bool IsScope(string yamlObject, Type scope)
        {
            Match script = SCRIPT_GUID.Match(yamlObject);
            return script.Success && AssetDatabase.LoadAssetAtPath<MonoScript>(
                AssetDatabase.GUIDToAssetPath(script.Groups["guid"].Value))?.GetClass() == scope;
        }
    }
}
