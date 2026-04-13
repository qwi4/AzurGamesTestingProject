using System.Collections.Generic;
using UnityEngine;
using Game.Domain.Units;
using Game.Domain.Enemies;
using Game.Application.Combat;
using Game.Presentation.Controllers;
using Game.Presentation.Grid;

namespace Game.Presentation.Units
{
    public class UnitFactory
    {
        private readonly GridView _gridView;
        private readonly AttackUseCase _attackUseCase;
        private readonly IReadOnlyList<Enemy> _enemies;
        private readonly Dictionary<int, ArcherController> _prefabByLevel;
        private readonly Dictionary<int, ArcherController> _controllers = new();
        private bool _globalPaused;

        public UnitFactory(GridView gridView, AttackUseCase attackUseCase, IReadOnlyList<Enemy> enemies,
            Dictionary<int, ArcherController> prefabByLevel)
        {
            _gridView = gridView;
            _attackUseCase = attackUseCase;
            _enemies = enemies;
            _prefabByLevel = prefabByLevel;
        }

        public ArcherController Spawn(PlacedUnit placed)
        {
            if (!_prefabByLevel.TryGetValue(placed.Level, out var prefab))
                prefab = _prefabByLevel[1];

            var worldPos = _gridView.CellToWorld(placed.CellX, placed.CellY);
            var controller = Object.Instantiate(prefab, worldPos, Quaternion.identity);

            controller.Init(_attackUseCase, _enemies);
            controller.SetPaused(_globalPaused);
            _controllers[placed.Id] = controller;

            return controller;
        }

        public void Destroy(int unitId)
        {
            if (_controllers.TryGetValue(unitId, out var controller))
            {
                Object.Destroy(controller.gameObject);
                _controllers.Remove(unitId);
            }
        }

        public ArcherController Get(int unitId)
        {
            _controllers.TryGetValue(unitId, out var controller);
            return controller;
        }

        public void SetAllPaused(bool paused)
        {
            _globalPaused = paused;

            foreach (var pair in _controllers)
                pair.Value.SetPaused(paused);
        }

        public void PlayAllVictory()
        {
            foreach (var pair in _controllers)
                pair.Value.View.PlayVictory();
        }
    }
}