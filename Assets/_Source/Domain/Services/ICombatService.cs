using System.Collections.Generic;
using Game.Domain.Enemies;

namespace Game.Domain.Services
{
    public interface ICombatService
    {
        Enemy FindTarget(IReadOnlyList<Enemy> enemies);
        void ApplyDamage(int damage, Enemy target);
        void ReserveDamage(Enemy enemy, int damage);
        void ReleaseDamage(Enemy enemy, int damage);
    }
}