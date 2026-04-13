using System;

namespace Game.Domain.Economy
{
    public class Wallet
    {
        private int _balance;

        public int Balance => _balance;

        public event Action<int> BalanceChanged;

        public Wallet(int initial = 0)
        {
            _balance = initial;
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;

            _balance += amount;
            BalanceChanged?.Invoke(_balance);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || _balance < amount)
                return false;

            _balance -= amount;
            BalanceChanged?.Invoke(_balance);
            return true;
        }
    }
}