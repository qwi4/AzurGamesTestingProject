using Game.Domain.Units;
using Game.Presentation.Units;

namespace Game.Presentation.Controllers
{
    public class UnitDeathController
    {
        private readonly UnitRegistry _unitRegistry;
        private readonly UnitFactory _unitFactory;

        public UnitDeathController(UnitRegistry unitRegistry, UnitFactory unitFactory)
        {
            _unitRegistry = unitRegistry;
            _unitFactory = unitFactory;
        }

        public void KillAll()
        {
            var units = _unitRegistry.GetAll();

            for (int i = units.Count - 1; i >= 0; i--)
            {
                var unit = units[i];
                var controller = _unitFactory.Get(unit.Id);

                if (controller != null)
                    controller.View.PlayDeath();
            }
        }
    }
}