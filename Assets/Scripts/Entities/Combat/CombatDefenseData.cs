using SoulsLike.Model;
using UnityEngine;

namespace SoulsLike.Entities.Combat
{
    /// <summary>Stores authored guard, poise, stance, and critical opportunity values.</summary>
    [CreateAssetMenu(fileName = "CombatDefenseData", menuName = "Data/Combat/CombatDefenseData")]
    public class CombatDefenseData : Data
    {
        [Header("Guard")]
        [SerializeField, Range(0f, 360f)] private float guardAngle = 120f;
        [SerializeField, Min(0f)] private float guardBreakDurationSeconds = 1.5f;

        [Header("Poise")]
        [SerializeField, Min(0f)] private float maxPoise = 100f;
        [SerializeField, Min(0f)] private float poiseRecoveryPerSecond = 25f;
        [SerializeField, Min(0f)] private float poiseRecoveryDelaySeconds = 1f;

        [Header("Stance")]
        [SerializeField, Min(0f)] private float maxStance = 100f;
        [SerializeField, Min(0f)] private float stanceRecoveryPerSecond = 10f;

        [Header("Critical Opportunity")]
        [SerializeField, Min(0f)] private float criticalOpportunityDurationSeconds = 2f;

        public float GuardAngle => guardAngle;
        public float GuardBreakDurationSeconds => guardBreakDurationSeconds;
        public float MaxPoise => maxPoise;
        public float PoiseRecoveryPerSecond => poiseRecoveryPerSecond;
        public float PoiseRecoveryDelaySeconds => poiseRecoveryDelaySeconds;
        public float MaxStance => maxStance;
        public float StanceRecoveryPerSecond => stanceRecoveryPerSecond;
        public float CriticalOpportunityDurationSeconds => criticalOpportunityDurationSeconds;
    }
}
