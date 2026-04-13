using System.Collections.Generic;
using Game.Domain.Enemies;

namespace Game.Domain.Services
{
    public class DamageTracker
    {
        private readonly Dictionary<Enemy, int> _reserved = new();

        public void Reserve(Enemy enemy, int damage)
        {
            if (!_reserved.ContainsKey(enemy))
                _reserved[enemy] = 0;

            _reserved[enemy] += damage;
        }

        public void Release(Enemy enemy, int damage)
        {
            if (!_reserved.ContainsKey(enemy))
                return;

            _reserved[enemy] -= damage;

            if (_reserved[enemy] <= 0)
                _reserved.Remove(enemy);
        }

        public int GetEffectiveHealth(Enemy enemy)
        {
            var reserved = _reserved.TryGetValue(enemy, out var value) ? value : 0;
            return enemy.CurrentHealth - reserved;
        }
    }
}