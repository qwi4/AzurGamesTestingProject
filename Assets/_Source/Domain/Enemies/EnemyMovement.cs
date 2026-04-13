using UnityEngine;

namespace Game.Domain.Enemies
{
    public class EnemyMovement
    {
        private readonly float _speed;
        private readonly Vector3[] _waypoints;
        private readonly int _attackZoneIndex;
        private int _currentIndex;
        private Vector3 _position;
        private float _spawnDelay;
        private bool _reachedEnd;

        public Vector3 Position => _position;
        public bool ReachedEnd => _reachedEnd;
        public bool IsWaiting => _spawnDelay > 0f;
        public bool IsInAttackZone => _currentIndex >= _attackZoneIndex;

        public EnemyMovement(Vector3[] waypoints, float speed, float spawnDelay, int attackZoneIndex)
        {
            _waypoints = waypoints;
            _speed = speed;
            _spawnDelay = spawnDelay;
            _attackZoneIndex = attackZoneIndex;
            _position = waypoints[0];
            _currentIndex = 1;
        }

        public bool Advance(float deltaTime)
        {
            if (_reachedEnd) return false;

            if (_spawnDelay > 0f)
            {
                _spawnDelay -= deltaTime;
                return false;
            }

            var target = _waypoints[_currentIndex];
            var step = _speed * deltaTime;
            _position = Vector3.MoveTowards(_position, target, step);

            if (Vector3.SqrMagnitude(_position - target) < 0.001f)
            {
                _currentIndex++;

                if (_currentIndex >= _waypoints.Length)
                {
                    _reachedEnd = true;
                    return true;
                }
            }

            return false;
        }
    }
}