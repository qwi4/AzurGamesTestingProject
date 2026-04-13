using System.Collections.Generic;
using UnityEngine;
using Game.Domain.Enemies;
using Game.Domain.Services;
using Game.Infrastructure.Configs;

namespace Game.Presentation.Enemies
{
    public class EnemyFactory
    {
        private readonly Transform _container;
        private readonly EnemySpawnService _spawnService;
        private readonly List<Enemy> _enemies = new();
        private readonly List<EnemyView> _views = new();

        public IReadOnlyList<Enemy> Enemies => _enemies;
        public IReadOnlyList<EnemyView> Views => _views;

        public EnemyFactory(Transform container, EnemySpawnService spawnService)
        {
            _container = container;
            _spawnService = spawnService;
        }

        public void SpawnWave(WaveConfig waveConfig)
        {
            for (int i = 0; i < waveConfig.Entries.Length; i++)
            {
                var entry = waveConfig.Entries[i];
                var cfg = entry.Config;
                var delay = waveConfig.SpawnInterval * i;

                var enemy = _spawnService.Create(cfg.Health, cfg.Reward, cfg.IsBoss, cfg.Speed, delay);

                var go = Object.Instantiate(cfg.Prefab.gameObject, enemy.Movement.Position, Quaternion.identity);
                go.transform.SetParent(_container);
                var view = go.GetComponent<EnemyView>();
                view.Bind(enemy);
                view.ApplyVisuals(cfg.Scale, cfg.Tint);

                _enemies.Add(enemy);
                _views.Add(view);
            }
        }
    }
}