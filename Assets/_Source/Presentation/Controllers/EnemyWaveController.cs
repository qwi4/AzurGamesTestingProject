using System.Collections.Generic;
using UnityEngine;
using Game.Domain.Enemies;
using Game.Domain.Services;
using Game.Presentation.Enemies;

namespace Game.Presentation.Controllers
{
    public class EnemyWaveController : MonoBehaviour
    {
        private EnemyWaveService _waveService;
        private IReadOnlyList<Enemy> _enemies;
        private IReadOnlyList<EnemyView> _enemyViews;
        private bool _initialized;

        public void Init(EnemyWaveService waveService, IReadOnlyList<Enemy> enemies, IReadOnlyList<EnemyView> enemyViews)
        {
            _waveService = waveService;
            _enemies = enemies;
            _enemyViews = enemyViews;
            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized) return;

            _waveService.Tick(_enemies, Time.deltaTime);

            for (int i = 0; i < _enemyViews.Count; i++)
                _enemyViews[i].SyncPosition();
        }
    }
}