using System;
using Game.Domain.Economy;
using Game.Domain.Grid;
using Game.Domain.Units;

namespace Game.Application.Economy
{
    public class BuyUnitUseCase
    {
        private readonly Wallet _wallet;
        private readonly Shop _shop;
        private readonly GameGrid _grid;
        private readonly UnitRegistry _unitRegistry;

        public event Action<PlacedUnit> UnitPurchased;

        public BuyUnitUseCase(Wallet wallet, Shop shop, GameGrid grid, UnitRegistry unitRegistry)
        {
            _wallet = wallet;
            _shop = shop;
            _grid = grid;
            _unitRegistry = unitRegistry;
        }

        public bool CanExecute()
        {
            return _shop.CanAfford(_wallet.Balance) && _grid.FindEmptyCell() != null;
        }

        public PlacedUnit Execute(UnitStats stats)
        {
            if (!_shop.CanAfford(_wallet.Balance))
                return null;

            var cell = _grid.FindEmptyCell();

            if (cell == null)
                return null;

            var price = _shop.Purchase();
            _wallet.TrySpend(price);

            var placed = _unitRegistry.Register(stats, cell.X, cell.Y);
            _grid.TryPlace(cell.X, cell.Y, placed.Id);

            UnitPurchased?.Invoke(placed);
            return placed;
        }
    }
}