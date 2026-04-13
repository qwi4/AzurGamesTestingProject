using Game.Application.Merge;
using Game.Domain.Units;
using Game.Presentation.Grid;
using Game.Presentation.Units;
using Game.Presentation.VFX;
using UnityEngine;

namespace Game.Presentation.Controllers
{
    public class MergeController
    {
        private readonly MergeUnitsUseCase _mergeUseCase;
        private readonly UnitStatsResolver _statsResolver;
        private readonly UnitFactory _unitFactory;
        private readonly UnitRegistry _unitRegistry;
        private readonly GridView _gridView;
        private readonly MergeEffect _mergeEffectPrefab;

        public MergeController(
            MergeUnitsUseCase mergeUseCase,
            UnitStatsResolver statsResolver,
            UnitFactory unitFactory,
            UnitRegistry unitRegistry,
            GridView gridView,
            MergeEffect mergeEffectPrefab)
        {
            _mergeUseCase = mergeUseCase;
            _statsResolver = statsResolver;
            _unitFactory = unitFactory;
            _unitRegistry = unitRegistry;
            _gridView = gridView;
            _mergeEffectPrefab = mergeEffectPrefab;
        }

        public bool TryMerge(int fromX, int fromY, int toX, int toY)
        {
            var first = _unitRegistry.GetAt(fromX, fromY);
            var second = _unitRegistry.GetAt(toX, toY);

            if (first == null || second == null) return false;

            var upgradedStats = _statsResolver.GetUpgradedStats(first.Level);
            if (upgradedStats == null) return false;

            var merged = _mergeUseCase.Execute(first, second, upgradedStats);
            if (merged == null) return false;

            _unitFactory.Destroy(first.Id);
            _unitFactory.Destroy(second.Id);

            var mergePos = _gridView.CellToWorld(toX, toY);

            var effect = Object.Instantiate(_mergeEffectPrefab, mergePos, Quaternion.identity);
            effect.Play(mergePos);

            var controller = _unitFactory.Spawn(merged);
            controller.BindPlacedUnit(merged);

            return true;
        }
    }
}