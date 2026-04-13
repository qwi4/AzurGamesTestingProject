using System;
using System.Collections.Generic;
using Game.Domain.Enemies;
using Game.Application.Economy;
using Game.Application.GameFlow;

namespace Game.Application.Combat
{
    public class EnemyDeathMediator
    {
        private readonly CollectRewardUseCase _collectRewardUseCase;
        private readonly GameOverUseCase _gameOverUseCase;
        private readonly List<Enemy> _subscribedEnemies = new();

        public event Action EnemyKilled;

        public EnemyDeathMediator(CollectRewardUseCase collectRewardUseCase, GameOverUseCase gameOverUseCase)
        {
            _collectRewardUseCase = collectRewardUseCase;
            _gameOverUseCase = gameOverUseCase;
        }

        public void SubscribeTo(IReadOnlyList<Enemy> enemies)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                enemies[i].Died += OnEnemyDied;
                _subscribedEnemies.Add(enemies[i]);
            }
        }

        public void UnsubscribeAll()
        {
            for (int i = 0; i < _subscribedEnemies.Count; i++)
                _subscribedEnemies[i].Died -= OnEnemyDied;

            _subscribedEnemies.Clear();
        }

        private void OnEnemyDied(Enemy enemy)
        {
            _collectRewardUseCase.Execute(enemy);
            _gameOverUseCase.OnEnemyDied();
            EnemyKilled?.Invoke();
        }
    }
}