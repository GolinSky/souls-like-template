using System;
using System.Collections.Generic;
using SoulsLike.Core;
using SoulsLike.Gameplay.Characters;
using UnityEngine;

namespace SoulsLike.Gameplay.Equipment
{
    [Serializable]
    public struct InitialInventoryEntry
    {
        [field: SerializeField] public ItemId ItemId { get; private set; }
        [field: SerializeField, Min(1)] public int Quantity { get; private set; }
    }

    [CreateAssetMenu(fileName = "InventoryData", menuName = "Data/InventoryData")]
    public sealed class InventoryData : Data
    {
        [SerializeField] private List<InitialInventoryEntry> initialEntries = new();

        public IReadOnlyList<InitialInventoryEntry> InitialEntries => initialEntries;
    }
}
