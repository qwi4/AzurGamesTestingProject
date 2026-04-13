using System.Collections.Generic;
using Game.Domain.Enemies;
using Game.Domain.Services;

namespace Game.Application.Combat
{
    public class AttackUseCase
    {
        private readonly ICombatService _combatService;

        public AttackUseCase(ICombatService combatService)
        {
            _combatService = combatService;
        }

        public Enemy FindTarget(IReadOnlyList<Enemy> enemies)
        {
            return _combatService.FindTarget(enemies);
        }

        public void ApplyDamage(int damage, Enemy target)
        {
            _combatService.ApplyDamage(damage, target);
        }

        public void ReserveDamage(Enemy enemy, int damage)
        {
            _combatService.ReserveDamage(enemy, damage);
        }

        public void ReleaseDamage(Enemy enemy, int damage)
        {
            _combatService.ReleaseDamage(enemy, damage);
        }
    }
}