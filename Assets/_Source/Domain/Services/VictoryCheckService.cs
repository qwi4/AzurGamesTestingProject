using System.Collections.Generic;
using Game.Domain.Enemies;

namespace Game.Domain.Services
{
    public class VictoryCheckService : IVictoryCheckService
    {
        public bool IsVictory(IReadOnlyList<Enemy> enemies)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].IsAlive)
                    return false;
            }

            return true;
        }
    }
}