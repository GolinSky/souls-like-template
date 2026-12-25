using SoulsLike.Gameplay.Characters;
using UnityEngine;

namespace SoulsLike.Flow
{
    public interface ICharacterFactory
    {
        Character CreateCharacter(Vector3? spawnPosition = null);
    }
}
