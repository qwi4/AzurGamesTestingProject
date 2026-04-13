namespace Game.Domain.Units
{
    public class Unit
    {
        public int Damage { get; }
        public float AttackCooldown { get; }

        private float _cooldown;

        public Unit(int damage, float attackCooldown)
        {
            Damage = damage;
            AttackCooldown = attackCooldown;
        }

        public bool CanAttack(float deltaTime)
        {
            if (_cooldown > 0f)
            {
                _cooldown -= deltaTime;
                return false;
            }

            return true;
        }

        public void ResetCooldown()
        {
            _cooldown = AttackCooldown;
        }
    }
}