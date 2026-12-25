using UnityEngine;

namespace SoulsLike.Gameplay.Enemy
{
    public interface IEnemyHealthUiSource
    {
        float CurrentHealth { get; }
        float MaxHealth { get; }
        Vector3 WorldPosition { get; }
    }
}
