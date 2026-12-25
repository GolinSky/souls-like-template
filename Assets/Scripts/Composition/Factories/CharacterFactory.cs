using System;
using UnityEngine;
using SoulsLike.Flow;
using SoulsLike.Gameplay.Characters;
using SoulsLike.Platform.Assets;
using VContainer.Unity;

namespace SoulsLike.Composition
{
    public class CharacterFactory : ICharacterFactory, IDisposable
    {
        private const string CHARACTER_PREFAB_KEY = "Character";

        private readonly LifetimeScope _parentScope;
        private readonly CharacterScopeInstaller _characterScopePrefab;
        private readonly IAssetService _assetService;

        private CharacterScopeInstaller _characterScope;

        public CharacterFactory(
            LifetimeScope parentScope,
            CharacterScopeInstaller characterScopePrefab,
            IAssetService assetService)
        {
            _parentScope = parentScope;
            _characterScopePrefab = characterScopePrefab;
            _assetService = assetService;
        }

        public Character CreateCharacter(Vector3? spawnPosition = null)
        {
            if (_characterScope != null)
            {
                throw new InvalidOperationException("A local player is already created for this factory.");
            }

            GameObject prefab = _assetService.LoadPrefab(CHARACTER_PREFAB_KEY);
            CharacterScopeInstaller scope = _parentScope.CreateChildFromPrefab(_characterScopePrefab);
            try
            {
                GameObject instance = UnityEngine.Object.Instantiate(prefab, scope.transform, true);
                instance.name = $"{nameof(Character)}_Instance";
                Character character = instance.GetComponent<Character>();
                character.StageSpawn(spawnPosition);
                scope.gameObject.SetActive(true);
                scope.BuildOnce();
                _characterScope = scope;
                return character;
            }
            catch (Exception)
            {
                // Nobody owns the scope yet; remove the half-built character and let the failure propagate.
                scope.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            if (_characterScope == null)
            {
                return;
            }

            CharacterScopeInstaller scope = _characterScope;
            _characterScope = null;
            scope.Dispose();
        }
    }
}
