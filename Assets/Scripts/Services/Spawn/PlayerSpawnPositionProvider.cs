using UnityEngine;

namespace SoulsLike.Services.Spawn
{
    public class PlayerSpawnPositionProvider : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;

        public Vector3 SpawnPosition => spawnPoint != null ? spawnPoint.position : transform.position;
    }
}
