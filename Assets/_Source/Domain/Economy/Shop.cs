using System;

namespace Game.Domain.Economy
{
    public class Shop
    {
        private int _currentPrice;
        private readonly int _priceIncrement;

        public int CurrentPrice => _currentPrice;

        public event Action<int> PriceChanged;

        public Shop(int initialPrice, int priceIncrement)
        {
            _currentPrice = initialPrice;
            _priceIncrement = priceIncrement;
        }

        public bool CanAfford(int balance)
        {
            return balance >= _currentPrice;
        }

        public int Purchase()
        {
            var paid = _currentPrice;
            _currentPrice += _priceIncrement;
            PriceChanged?.Invoke(_currentPrice);
            return paid;
        }
    }
}