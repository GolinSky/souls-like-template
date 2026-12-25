using System;
using SoulsLike.Gameplay.Characters;

namespace SoulsLike.Gameplay.Combat
{
    [Serializable]
    public struct DamageResult
    {
        public long SourceEntityId;
        public float IncomingAmount;
        public float HealthDamageAmount;
        public HealthStats NewStats;
        public bool Killed;
    }
}
