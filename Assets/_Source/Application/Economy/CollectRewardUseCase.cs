using System;
using Game.Domain.Economy;
using Game.Domain.Enemies;

namespace Game.Application.Economy
{
    public class CollectRewardUseCase
    {
        private readonly Wallet _wallet;

        public event Action<int, Enemy> RewardCollected;

        public CollectRewardUseCase(Wallet wallet)
        {
            _wallet = wallet;
        }

        public void Execute(Enemy enemy)
        {
            var reward = enemy.Reward;
            _wallet.Add(reward);
            RewardCollected?.Invoke(reward, enemy);
        }
    }
}