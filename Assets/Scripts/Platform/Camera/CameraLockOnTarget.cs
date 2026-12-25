using UnityEngine;

namespace SoulsLike.Platform.Cameras
{
    /// <summary>The locked-on target as gameplay sees it this frame.</summary>
    public readonly struct CameraLockOnTarget
    {
        public long Id { get; }
        public Vector3 Position { get; }
        public Vector3 LockPoint { get; }

        public CameraLockOnTarget(long id, Vector3 position, Vector3 lockPoint)
        {
            Id = id;
            Position = position;
            LockPoint = lockPoint;
        }
    }
}
