using System.Collections.Generic;
using Game.Domain.Enemies;

namespace Game.Domain.Services
{
    public class CombatService : ICombatService
    {
        private readonly DamageTracker _damageTracker;

        public CombatService(DamageTracker damageTracker)
        {
            _damageTracker = damageTracker;
        }

        public Enemy FindTarget(IReadOnlyList<Enemy> enemies)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];

                if (!enemy.IsAlive) continue;
                if (enemy.Movement.IsWaiting) continue;
                if (!enemy.Movement.IsInAttackZone) continue;
                if (_damageTracker.GetEffectiveHealth(enemy) <= 0) continue;

                return enemy;
            }

            return null;
        }

        public void ApplyDamage(int damage, Enemy target)
        {
            target.TakeDamage(damage);
        }

        public void ReserveDamage(Enemy enemy, int damage)
        {
            _damageTracker.Reserve(enemy, damage);
        }

        public void ReleaseDamage(Enemy enemy, int damage)
        {
            _damageTracker.Release(enemy, damage);
        }
    }
}