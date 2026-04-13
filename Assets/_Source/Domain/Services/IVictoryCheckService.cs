using System.Collections.Generic;
using Game.Domain.Enemies;

namespace Game.Domain.Services
{
    public interface IVictoryCheckService
    {
        bool IsVictory(IReadOnlyList<Enemy> enemies);
    }
}