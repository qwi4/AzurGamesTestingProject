using UnityEngine;
using Game.Presentation.Enemies;

namespace Game.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "Game/Enemy Config")]
    public class EnemyConfig : ScriptableObject
    {
        [SerializeField] private int _health = 10;
        [SerializeField] private int _reward = 10;
        [SerializeField] private float _speed = 2f;
        [SerializeField] private bool _isBoss;
        [SerializeField] private float _scale = 1f;
        [SerializeField] private Color _tint = Color.white;
        [SerializeField] private EnemyView _prefab;

        public int Health => _health;
        public int Reward => _reward;
        public float Speed => _speed;
        public bool IsBoss => _isBoss;
        public float Scale => _scale;
        public Color Tint => _tint;
        public EnemyView Prefab => _prefab;
    }
}