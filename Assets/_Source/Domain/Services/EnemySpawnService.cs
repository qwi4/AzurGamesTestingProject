using Game.Domain.Enemies;
using UnityEngine;

namespace Game.Domain.Services
{
    public class EnemySpawnService
    {
        private readonly Vector3[] _waypoints;
        private readonly int _attackZoneIndex;

        public EnemySpawnService(Vector3[] waypoints, int attackZoneIndex)
        {
            _waypoints = waypoints;
            _attackZoneIndex = attackZoneIndex;
        }

        public Enemy Create(int health, int reward, bool isBoss, float speed, float spawnDelay)
        {
            var movement = new EnemyMovement(_waypoints, speed, spawnDelay, _attackZoneIndex);
            return new Enemy(health, reward, isBoss, movement);
        }
    }
}