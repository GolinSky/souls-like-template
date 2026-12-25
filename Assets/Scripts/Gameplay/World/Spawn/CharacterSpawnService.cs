using System;
using System.Collections.Generic;
using SoulsLike.Core;
using SoulsLike.Platform.Scenes;
using UnityEngine;

namespace SoulsLike.Gameplay.World
{
    public sealed class CharacterSpawnService
    {
        private enum PendingSpawnKind
        {
            None,
            SavedPosition,
            UnresolvedGrace,
            ResolvedGracePosition
        }

        private readonly SaveStore<CharacterSpawnData> _store;
        private readonly LocationData _locationData;
        private readonly ISceneService _sceneService;
        private readonly Dictionary<GraceId, Vector3> _gracePositions = new();

        private PendingSpawnKind _pendingSpawnKind;
        private GraceId _pendingGraceId;
        private Vector3 _pendingPosition;

        public CharacterSpawnService(
            ISaveService saveService,
            LocationData locationData,
            ISceneService sceneService)
        {
            _store = new SaveStore<CharacterSpawnData>(saveService, nameof(SaveKeys.CharacterSpawn));
            _locationData = locationData;
            _sceneService = sceneService;
        }

        public SceneType PrepareResume()
        {
            BeginSpawnRequest();
            if (!_store.Exists)
            {
                return _sceneService.DefaultScene;
            }

            CharacterSpawnData data = _store.LoadOrCreate();
            if (data.ResumesAtGrace)
            {
                return PrepareGraceSpawn(data.LastGraceId);
            }

            if (data.HasCurrentPosition)
            {
                _pendingSpawnKind = PendingSpawnKind.SavedPosition;
                _pendingPosition = data.CurrentPosition;
                return data.CurrentScene;
            }

            return PrepareGraceSpawn(data.LastGraceId);
        }

        public SceneType PrepareGraceSpawn(GraceId graceId)
        {
            BeginSpawnRequest();
            _pendingSpawnKind = PendingSpawnKind.UnresolvedGrace;
            _pendingGraceId = graceId;
            return _locationData.GetLocation(graceId).Id;
        }

        public SceneType PrepareRespawn()
        {
            CharacterSpawnData data = _store.LoadOrCreate();
            return PrepareGraceSpawn(data.LastGraceId);
        }

        public bool TryGetPendingGrace(out GraceId graceId)
        {
            graceId = _pendingGraceId;
            return _pendingSpawnKind == PendingSpawnKind.UnresolvedGrace;
        }

        public void ResolvePendingGrace(Vector3 position)
        {
            if (_pendingSpawnKind != PendingSpawnKind.UnresolvedGrace)
            {
                throw new InvalidOperationException("A grace spawn can only be resolved while a grace request is pending.");
            }

            _pendingPosition = position;
            _pendingSpawnKind = PendingSpawnKind.ResolvedGracePosition;
        }

        /// <summary>Reads the pending spawn without using it up; call <see cref="CommitSpawn"/> once the character exists.</summary>
        public bool TryGetSpawn(out Vector3 position, out bool startsOnGrace)
        {
            if (_pendingSpawnKind == PendingSpawnKind.UnresolvedGrace)
            {
                throw new InvalidOperationException("The pending grace spawn must be resolved by GraceSystem before creating the character.");
            }

            if (_pendingSpawnKind == PendingSpawnKind.None)
            {
                position = default;
                startsOnGrace = false;
                return false;
            }

            position = _pendingPosition;
            startsOnGrace = _pendingSpawnKind == PendingSpawnKind.ResolvedGracePosition;
            return true;
        }

        /// <summary>Uses up the pending spawn and saves a grace arrival as the new checkpoint.</summary>
        public void CommitSpawn()
        {
            if (_pendingSpawnKind == PendingSpawnKind.ResolvedGracePosition)
            {
                CharacterSpawnData data = _store.LoadOrCreate();
                data.ResumesAtGrace = true;
                data.HasCurrentPosition = true;
                data.CurrentScene = _locationData.GetLocation(_pendingGraceId).Id;
                data.CurrentPosition = _pendingPosition;
                data.LastGraceId = _pendingGraceId;
                _store.Save(data);
            }

            ClearPendingSpawn();
        }

        public void SaveCurrentPosition(Vector3 position)
        {
            CharacterSpawnData data = _store.LoadOrCreate();
            data.ResumesAtGrace = false;
            data.HasCurrentPosition = true;
            data.CurrentScene = _sceneService.CurrentScene;
            data.CurrentPosition = position;
            _store.Save(data);
        }

        public void SaveLastGrace(GraceId graceId)
        {
            CharacterSpawnData data = _store.LoadOrCreate();
            data.ResumesAtGrace = true;
            data.LastGraceId = graceId;
            _store.Save(data);
        }

        public void RegisterGracePosition(GraceId graceId, Vector3 position)
        {
            _gracePositions[graceId] = position;
        }

        public bool IsLastGraceInCurrentScene =>
            _locationData.GetLocation(_store.LoadOrCreate().LastGraceId).Id == _sceneService.CurrentScene;

        public Vector3 GetLastGracePosition()
        {
            CharacterSpawnData data = _store.LoadOrCreate();
            SceneType graceScene = _locationData.GetLocation(data.LastGraceId).Id;
            if (graceScene != _sceneService.CurrentScene)
            {
                throw new InvalidOperationException(
                    $"Last grace {data.LastGraceId} belongs to scene {graceScene}, but the current scene is {_sceneService.CurrentScene}.");
            }

            if (!_gracePositions.TryGetValue(data.LastGraceId, out Vector3 position))
            {
                throw new InvalidOperationException(
                    $"Last grace {data.LastGraceId} has no registered position in the current scene.");
            }

            return position;
        }

        /// <summary>Rejects a request during a transition, so the accepted request keeps its own spawn.</summary>
        private void BeginSpawnRequest()
        {
            if (_sceneService.IsLoadingScene)
            {
                throw new InvalidOperationException("A spawn cannot be requested while a scene transition is in progress.");
            }

            ClearPendingSpawn();
        }

        private void ClearPendingSpawn()
        {
            _pendingSpawnKind = PendingSpawnKind.None;
            _pendingGraceId = default;
            _pendingPosition = default;
        }

        public void WipeSave()
        {
            ClearPendingSpawn();
            _store.Delete();
        }
    }
}
