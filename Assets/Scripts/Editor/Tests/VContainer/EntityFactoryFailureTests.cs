using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using SoulsLike.Composition;
using SoulsLike.Gameplay.Enemy;
using SoulsLike.Platform.Assets;
using SoulsLike.Platform.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using VContainer.Unity;

namespace SoulsLike.Editor.Tests.DependencyInjection
{
    /// <summary>
    /// The parent scope has no container, so every entity build fails. Edit Mode refuses the Object.Destroy call
    /// of the cleanup and logs it; that log is the evidence that the factory disposed the scope.
    /// </summary>
    public sealed class EntityFactoryFailureTests
    {
        private const string CATALOG_PATH = "Assets/Settings/Data/Enemy/EnemyCatalog.asset";
        private const string CHARACTER_PATH = "Assets/Prefabs/Models/Character/Character.prefab";

        private static readonly Regex DestroyLog = new("Destroy may not be called from edit mode");

        private GameObject _parentObject;
        private GameObject _scopePrefab;
        private LifetimeScope _parentScope;

        [SetUp]
        public void SetUp()
        {
            _parentObject = new GameObject("EntityFactory_Parent");
            _parentScope = _parentObject.AddComponent<LifetimeScope>();
            _scopePrefab = new GameObject("EntityFactory_ScopePrefab");
            _scopePrefab.SetActive(false);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_scopePrefab);
            UnityEngine.Object.DestroyImmediate(_parentObject);
        }

        [Test]
        public void CreateCharacter_BuildFails_DisposesTheScopeAndPropagates()
        {
            var factory = new CharacterFactory(
                _parentScope,
                _scopePrefab.AddComponent<CharacterScopeInstaller>(),
                new CharacterAssetService());

            LogAssert.Expect(LogType.Error, DestroyLog);
            Assert.Catch<Exception>(() => factory.CreateCharacter());
        }

        [Test]
        public void CreateEnemy_BuildFails_DisposesTheScopeAndPropagates()
        {
            var factory = new EnemyFactory(
                _parentScope,
                _scopePrefab.AddComponent<EnemyScopeInstaller>(),
                new AlwaysHitNavMeshService());
            EnemyCatalog catalog = AssetDatabase.LoadAssetAtPath<EnemyCatalog>(CATALOG_PATH);

            LogAssert.Expect(LogType.Error, DestroyLog);
            Assert.Catch<Exception>(() => factory.CreateEnemy(
                Vector3.zero,
                Quaternion.identity,
                catalog.GetDefinition(EnemyId.ErikaMelee),
                new EnemyGroupCoordinator(1, 1f)));
        }

        private sealed class CharacterAssetService : IAssetService
        {
            public TSource Load<TSource>(string key) where TSource : UnityEngine.Object =>
                AssetDatabase.LoadAssetAtPath<TSource>(CHARACTER_PATH);

            public GameObject LoadPrefab(string key) => Load<GameObject>(key);
        }

        private sealed class AlwaysHitNavMeshService : INavMeshService
        {
            public bool TrySamplePosition(
                Vector3 position, float maxDistance, NavMeshQueryFilter queryFilter, out NavMeshHit hit)
            {
                hit = new NavMeshHit { position = position };
                return true;
            }

            public bool TrySampleNearestPosition(Vector3 position, NavMeshQueryFilter queryFilter, out NavMeshHit hit)
            {
                hit = new NavMeshHit { position = position };
                return true;
            }
        }
    }
}
