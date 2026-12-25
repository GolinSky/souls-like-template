using System;

namespace SoulsLike.Gameplay.Combat
{
    [Serializable]
    public struct DamageRequest
    {
        public long SourceEntityId;
        public float Amount;
    }
}
