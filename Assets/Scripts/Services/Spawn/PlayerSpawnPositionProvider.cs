using UnityEngine;

namespace SoulsLike.Gameplay.World
{
    public class PlayerSpawnPositionProvider : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;

        public Vector3 SpawnPosition => spawnPoint != null ? spawnPoint.position : transform.position;
    }
}
