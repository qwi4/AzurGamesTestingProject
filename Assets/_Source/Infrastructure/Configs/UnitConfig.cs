using UnityEngine;
using Game.Presentation.Controllers;

namespace Game.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "UnitConfig", menuName = "Game/Unit Config")]
    public class UnitConfig : ScriptableObject
    {
        [SerializeField] private int _level = 1;
        [SerializeField] private int _damage = 5;
        [SerializeField] private float _attackCooldown = 1.5f;
        [SerializeField] private ArcherController _prefab;

        public int Level => _level;
        public int Damage => _damage;
        public float AttackCooldown => _attackCooldown;
        public ArcherController Prefab => _prefab;
    }
}