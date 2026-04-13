using System.Collections.Generic;
using Game.Domain.Enemies;
using Game.Domain.GameFlow;
using Game.Domain.Services;

namespace Game.Application.GameFlow
{
    public class GameOverUseCase
    {
        private readonly GameState _gameState;
        private readonly IVictoryCheckService _victoryCheckService;
        private readonly IReadOnlyList<Enemy> _enemies;

        public GameOverUseCase(GameState gameState, IVictoryCheckService victoryCheckService, IReadOnlyList<Enemy> enemies)
        {
            _gameState = gameState;
            _victoryCheckService = victoryCheckService;
            _enemies = enemies;
        }

        public void OnEnemyDied()
        {
            if (_gameState.IsFinished) return;

            if (_victoryCheckService.IsVictory(_enemies))
                _gameState.Win();
        }

        public void OnEnemyReachedBase()
        {
            if (_gameState.IsFinished) return;

            _gameState.Lose();
        }
    }
}