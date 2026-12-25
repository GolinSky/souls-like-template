using UnityEngine;

namespace SoulsLike.Gameplay.Characters
{
    /// <summary>Provides local camera and control state without exposing Character internals.</summary>
    public readonly struct PlayerSessionSnapshot
    {
        public Transform CameraTarget { get; }
        public bool IsGrounded { get; }
        public float VerticalVelocity { get; }
        public bool ShouldUpdateCamera { get; }
        public bool CanRotateCamera { get; }

        public PlayerSessionSnapshot(
            Transform cameraTarget, bool isGrounded, float verticalVelocity,
            bool shouldUpdateCamera, bool canRotateCamera)
        {
            CameraTarget = cameraTarget;
            IsGrounded = isGrounded;
            VerticalVelocity = verticalVelocity;
            ShouldUpdateCamera = shouldUpdateCamera;
            CanRotateCamera = canRotateCamera;
        }
    }
}
