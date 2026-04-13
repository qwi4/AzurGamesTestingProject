using Game.Domain.Grid;
using Game.Domain.Units;
using Game.Presentation.Grid;
using Game.Presentation.Units;

namespace Game.Presentation.Controllers
{
    public class UnitMoveController
    {
        private readonly GameGrid _grid;
        private readonly UnitRegistry _unitRegistry;
        private readonly UnitFactory _unitFactory;
        private readonly GridView _gridView;

        public UnitMoveController(
            GameGrid grid,
            UnitRegistry unitRegistry,
            UnitFactory unitFactory,
            GridView gridView)
        {
            _grid = grid;
            _unitRegistry = unitRegistry;
            _unitFactory = unitFactory;
            _gridView = gridView;
        }

        public bool TryMove(int fromX, int fromY, int toX, int toY)
        {
            var unit = _unitRegistry.GetAt(fromX, fromY);
            if (unit == null) return false;

            var moved = _grid.TryMove(fromX, fromY, toX, toY);
            if (!moved) return false;

            unit.MoveTo(toX, toY);

            var controller = _unitFactory.Get(unit.Id);
            if (controller != null)
                controller.transform.position = _gridView.CellToWorld(toX, toY);

            return true;
        }
    }
}