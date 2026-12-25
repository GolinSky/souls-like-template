using UnityEngine;
using SoulsLike.Platform.Settings;

namespace SoulsLike.Platform.Cameras
{
    public interface ICameraService
    {
        void SetTarget(Transform target);
        void UpdateFollowTarget(bool grounded, float verticalVelocity);
        /// <summary>A null target releases an active lock-on.</summary>
        void UpdateRotation(Vector2 look, CameraLockOnTarget? lockOnTarget);
        float GetYaw();
        void SetLockOnTarget(in CameraLockOnTarget target);
        void ClearLockOnTarget();
        void RecenterCamera();
        Camera GetMainCamera();
        void GenerateImpulse(Vector3 position, Vector3 velocity);
        void ApplySettings(CameraSettingsData settings);
    }
}
