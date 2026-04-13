namespace Game.Domain.Units
{
    public class UnitStats
    {
        public int Level { get; }
        public int Damage { get; }
        public float AttackCooldown { get; }

        public UnitStats(int level, int damage, float attackCooldown)
        {
            Level = level;
            Damage = damage;
            AttackCooldown = attackCooldown;
        }
    }
}