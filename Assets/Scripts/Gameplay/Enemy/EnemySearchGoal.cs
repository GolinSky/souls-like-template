using System;
using UnityEngine;
using UnityEngine.AI;
using SoulsLike.Platform.Navigation;

namespace SoulsLike.Gameplay.Enemy
{
    /// <summary>Owns the search goal: the points around the last known position, the pauses and the time limit.</summary>
    public sealed class EnemySearchGoal
    {
        private readonly EnemyActor _actor;
        private readonly EnemyNavigationMotor _motor;
        private readonly EnemySteering _steering;
        private readonly EnemyPerception _perception;
        private readonly INavMeshService _navMeshService;

        private float _searchUntil;
        private float _searchPauseUntil;
        private EnemyMemory? _searchMemory;
        private Vector3[] _searchPoints = Array.Empty<Vector3>();
        private int _searchPointIndex;

        public EnemySearchGoal(
            EnemyActor actor,
            EnemyNavigationMotor motor,
            EnemySteering steering,
            EnemyPerception perception,
            INavMeshService navMeshService)
        {
            _actor = actor;
            _motor = motor;
            _steering = steering;
            _perception = perception;
            _navMeshService = navMeshService;
        }

        /// <summary>Starts the time limit. Restarting on newer memory does not extend it.</summary>
        public void Enter(float now)
        {
            _searchUntil = now + _actor.BehaviourProfile.SearchSeconds;
        }

        public void SearchAround(in EnemyMemory memory)
        {
            _searchMemory = memory;
            _searchPoints = BuildSearchPoints(memory);
            _searchPointIndex = 0;
            _searchPauseUntil = 0f;
        }

        /// <summary>Returns false when the search is over.</summary>
        public bool Tick(float now, float deltaTime)
        {
            if (!_perception.TryGetRecentMemory(now, out EnemyMemory memory)
                || now >= _searchUntil)
            {
                return false;
            }

            if (_searchMemory.HasValue
                && _searchMemory.Value.LastConfirmedTime != memory.LastConfirmedTime)
            {
                SearchAround(memory);
                return true;
            }

            if (_searchPointIndex >= _searchPoints.Length)
            {
                _motor.Stop();
                _steering.Rotate(_actor.BehaviourProfile.SearchTurnSpeed, deltaTime);
                return true;
            }

            Vector3 point = _searchPoints[_searchPointIndex];
            if (!_motor.IsWithin(point, _actor.BehaviourProfile.ArrivalDistance))
            {
                _steering.MoveTo(point);
                return true;
            }

            _motor.Stop();
            _steering.Face(memory.LastKnownPosition, _actor.BehaviourProfile.SearchTurnSpeed, deltaTime);
            if (_searchPauseUntil <= 0f)
            {
                _searchPauseUntil = now + _actor.BehaviourProfile.SearchPauseSeconds;
                return true;
            }

            if (now >= _searchPauseUntil)
            {
                _searchPointIndex++;
                _searchPauseUntil = 0f;
            }

            return true;
        }

        private Vector3[] BuildSearchPoints(in EnemyMemory memory)
        {
            int requestedCount = _actor.BehaviourProfile.SearchPointCount;
            if (requestedCount == 0 || _actor.BehaviourProfile.SearchPointRadius <= 0f)
            {
                return Array.Empty<Vector3>();
            }

            NavMeshAgent agent = _actor.NavMeshAgent;
            var filter = new NavMeshQueryFilter
            {
                agentTypeID = agent.agentTypeID,
                areaMask = agent.areaMask
            };
            Vector3 forward = memory.LastKnownPosition - _actor.transform.position;
            forward.y = 0f;
            if (forward.sqrMagnitude == 0f)
            {
                forward = _actor.transform.forward;
                forward.y = 0f;
            }

            int offset = ((int)memory.StimulusType + (memory.EntityId.HasValue
                ? (int)(memory.EntityId.Value & 3)
                : 0)) & 3;
            var points = new Vector3[requestedCount];
            int count = 0;
            for (int index = 0; index < requestedCount; index++)
            {
                Vector3 direction = Quaternion.AngleAxis(90f * ((offset + index) & 3), Vector3.up)
                    * forward.normalized;
                Vector3 requested = memory.LastKnownPosition
                    + direction * _actor.BehaviourProfile.SearchPointRadius;
                if (_navMeshService.TrySamplePosition(
                        requested,
                        _actor.BehaviourProfile.SearchPointRadius,
                        filter,
                        out NavMeshHit hit))
                {
                    points[count++] = hit.position;
                }
            }

            if (count == requestedCount)
            {
                return points;
            }

            Array.Resize(ref points, count);
            return points;
        }
    }
}
