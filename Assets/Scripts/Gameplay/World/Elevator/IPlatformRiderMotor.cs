using UnityEngine;

namespace SoulsLike.Gameplay.World
{
    public interface IPlatformRiderMotor
    {
        bool IsSupportedBy(Collider supportCollider);
        void ApplyPlatformDisplacement(Vector3 displacement);
        void SynchronizeAfterPlatformRide();
    }
}
