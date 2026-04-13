using System;
using Game.Domain.Grid;
using Game.Domain.Units;
using Game.Domain.Services;

namespace Game.Application.Merge
{
    public class MergeUnitsUseCase
    {
        private readonly IMergeService _mergeService;
        private readonly GameGrid _grid;
        private readonly UnitRegistry _unitRegistry;

        public event Action<PlacedUnit, PlacedUnit, PlacedUnit> Merged;

        public MergeUnitsUseCase(IMergeService mergeService, GameGrid grid, UnitRegistry unitRegistry)
        {
            _mergeService = mergeService;
            _grid = grid;
            _unitRegistry = unitRegistry;
        }

        public PlacedUnit Execute(PlacedUnit first, PlacedUnit second, UnitStats upgradedStats)
        {
            if (!_mergeService.CanMerge(first, second))
                return null;

            var targetX = second.CellX;
            var targetY = second.CellY;

            var firstCell = _grid.GetCell(first.CellX, first.CellY);
            var secondCell = _grid.GetCell(targetX, targetY);

            firstCell.Clear();
            secondCell.Clear();

            _unitRegistry.Unregister(first.Id);
            _unitRegistry.Unregister(second.Id);

            var merged = _unitRegistry.Register(upgradedStats, targetX, targetY);
            _grid.TryPlace(targetX, targetY, merged.Id);

            Merged?.Invoke(first, second, merged);

            return merged;
        }
    }
}