using System;
using SoulsLike.Entities.Character;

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
