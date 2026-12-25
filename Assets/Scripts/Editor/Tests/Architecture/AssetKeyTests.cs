using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mono.Cecil;
using NUnit.Framework;
using SoulsLike.Gameplay.Characters;
using SoulsLike.Platform.Assets;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Architecture
{
    // Rename safety (refactor wave W0-b). UI prefabs and data assets are loaded by class name through
    // AssetMappingData, so renaming a class can break a load without a compile error. The loaded types are read from
    // the compiled CreateUi<T>() and RegisterScriptableObject<T>() calls, so a new call site is covered by itself.
    public sealed class AssetKeyTests
    {
        private const string MAPPING_KEY = "AssetMappingData";
        private const string CHARACTER_KEY = "Character";

        [Test]
        public void EveryCreatedUi_ResolvesToAPrefabWithThatComponent()
        {
            AssetMappingData mapping = LoadByKey<AssetMappingData>(MAPPING_KEY);
            System.Type[] uiTypes = FindGenericArguments("CreateUi");

            Assert.That(uiTypes, Is.Not.Empty);
            Assert.That(uiTypes.Where(type => !HasOnRoot(LoadByKey<GameObject>(mapping.GetUiKey(type.Name)), type)), Is.Empty,
                "No addressable prefab with this component on its root.");
        }

        [Test]
        public void EveryRegisteredScriptableObject_ResolvesToAnAsset()
        {
            AssetMappingData mapping = LoadByKey<AssetMappingData>(MAPPING_KEY);
            System.Type[] dataTypes = FindGenericArguments("RegisterScriptableObject");

            Assert.That(dataTypes, Is.Not.Empty);
            Assert.That(dataTypes.Where(type => !type.IsInstanceOfType(LoadByKey<ScriptableObject>(mapping.GetScriptableObjectKey(type.Name)))),
                Is.Empty, "No addressable asset of this type.");
        }

        [Test]
        public void CharacterKey_ResolvesToTheCharacterPrefab()
        {
            Assert.That(LoadByKey<GameObject>(CHARACTER_KEY).GetComponent<Character>(), Is.Not.Null);
        }

        private static bool HasOnRoot(GameObject prefab, System.Type type)
        {
            return prefab != null && prefab.GetComponent(type) != null;
        }

        // Same lookup as Addressables at runtime: a key is an entry's address or its GUID.
        private static TAsset LoadByKey<TAsset>(string key) where TAsset : Object
        {
            List<AddressableAssetEntry> entries = new();
            AddressableAssetSettingsDefaultObject.Settings.GetAllAssets(entries, false);
            AddressableAssetEntry entry = entries.FirstOrDefault(candidate => candidate.address == key || candidate.guid == key);
            return entry == null ? null : AssetDatabase.LoadAssetAtPath<TAsset>(entry.AssetPath);
        }

        private static System.Type[] FindGenericArguments(string methodName)
        {
            return CompiledAssemblyReader.PRODUCTION_ASSEMBLIES
                .SelectMany(source => FindGenericArguments(source, methodName))
                .Distinct()
                .ToArray();
        }

        private static System.Type[] FindGenericArguments(Assembly source, string methodName)
        {
            using AssemblyDefinition assembly = CompiledAssemblyReader.Open(source);
            return assembly.MainModule.Types
                .SelectMany(CompiledAssemblyReader.WithNested)
                .SelectMany(type => type.Methods)
                .Where(method => method.HasBody)
                .SelectMany(method => method.Body.Instructions)
                .Select(instruction => instruction.Operand)
                .OfType<GenericInstanceMethod>()
                .Where(call => call.Name == methodName && !call.GenericArguments[0].IsGenericParameter)
                .Select(call => CompiledAssemblyReader.FindProductionType(call.GenericArguments[0].FullName))
                .ToArray();
        }
    }
}
