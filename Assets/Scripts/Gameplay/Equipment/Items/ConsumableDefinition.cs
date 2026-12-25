using System;
using UnityEngine;

namespace SoulsLike.Gameplay.Equipment
{
    [Serializable]
    public sealed class ConsumableDefinition
    {
        [SerializeField] private ItemId itemId;
        [SerializeField] private ItemUseType useType;
        [SerializeField, Min(0f)] private float effectAmount;
        [SerializeField, Min(0f)] private float durationSeconds;

        public ItemId ItemId => itemId;
        public ItemUseType UseType => useType;
        public float EffectAmount => effectAmount;
        public float DurationSeconds => durationSeconds;
    }
}
