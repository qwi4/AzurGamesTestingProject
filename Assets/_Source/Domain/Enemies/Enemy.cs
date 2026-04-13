using System;

namespace Game.Domain.Enemies
{
    public class Enemy
    {
        private int _health;

        public int MaxHealth { get; }
        public int CurrentHealth => _health;
        public int Reward { get; }
        public bool IsBoss { get; }
        public bool IsAlive => _health > 0;
        public EnemyMovement Movement { get; }

        public event Action<int> Damaged;
        public event Action<Enemy> Died;

        public Enemy(int health, int reward, bool isBoss, EnemyMovement movement)
        {
            MaxHealth = health;
            _health = health;
            Reward = reward;
            IsBoss = isBoss;
            Movement = movement;
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive) return;

            _health -= damage;

            if (_health < 0)
                _health = 0;

            Damaged?.Invoke(damage);

            if (!IsAlive)
                Died?.Invoke(this);
        }
    }
}