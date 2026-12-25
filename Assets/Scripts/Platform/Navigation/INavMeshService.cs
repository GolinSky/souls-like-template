using UnityEngine;
using UnityEngine.AI;

namespace SoulsLike.Platform.Navigation
{
    public interface INavMeshService
    {
        bool TrySamplePosition(
            Vector3 position,
            float maxDistance,
            NavMeshQueryFilter queryFilter,
            out NavMeshHit hit);

        bool TrySampleNearestPosition(
            Vector3 position,
            NavMeshQueryFilter queryFilter,
            out NavMeshHit hit);
    }
}
