using System;
using System.Collections.Generic;
using Game.Domain.Enemies;

namespace Game.Domain.Services
{
    public class EnemyWaveService
    {
        private bool _paused;
        private bool _stopped;

        public bool Paused => _paused;

        public event Action EnemyReachedBase;

        public void SetPaused(bool paused)
        {
            _paused = paused;
        }

        public void Stop()
        {
            _stopped = true;
        }

        public void Tick(IReadOnlyList<Enemy> enemies, float deltaTime)
        {
            if (_paused || _stopped) return;

            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];

                if (!enemy.IsAlive) continue;

                bool justReachedEnd = enemy.Movement.Advance(deltaTime);

                if (justReachedEnd)
                    EnemyReachedBase?.Invoke();
            }
        }
    }
}