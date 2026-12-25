using System;
using UnityEngine;

namespace SoulsLike.Gameplay.Combat
{
    [Serializable]
    public struct DamageRequest
    {
        public long SourceEntityId;
        public float Amount;
        public Vector3 HitPoint;
        public int HitZone;
    }
}
