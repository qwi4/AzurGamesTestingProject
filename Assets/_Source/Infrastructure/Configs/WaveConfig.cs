using UnityEngine;

namespace Game.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "Game/Wave Config")]
    public class WaveConfig : ScriptableObject
    {
        [System.Serializable]
        public class EnemySpawnEntry
        {
            [SerializeField] private EnemyConfig _config;

            public EnemyConfig Config => _config;
        }
        
        [SerializeField] private EnemySpawnEntry[] _entries;
        [SerializeField] private float _spawnInterval = 1.5f;

        public EnemySpawnEntry[] Entries => _entries;
        public float SpawnInterval => _spawnInterval;
    }
}