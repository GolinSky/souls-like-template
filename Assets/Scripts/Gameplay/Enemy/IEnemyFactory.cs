using UnityEngine;

namespace SoulsLike.Gameplay.Enemy
{
    public interface IEnemyFactory
    {
        EnemyActor CreateEnemy(
            EnemySpawner spawn,
            EnemyCatalog.Definition definition,
            EnemyGroupCoordinator groupCoordinator);

        EnemyActor CreateEnemy(
            Vector3 position,
            Quaternion rotation,
            EnemyCatalog.Definition definition,
            EnemyGroupCoordinator groupCoordinator,
            Vector3[] patrolPositions = null,
            int randomSeedOffset = 0,
            string spawnName = null);
    }
}
