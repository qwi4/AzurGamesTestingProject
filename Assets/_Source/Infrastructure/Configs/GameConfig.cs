using UnityEngine;

namespace Game.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [SerializeField] private UnitConfig _starterUnit;
        [SerializeField] private UnitConfig[] _unitTiers;
        [SerializeField] private ShopConfig _shopConfig;
        [SerializeField] private WaveConfig _waveConfig;
        [SerializeField] private TutorialConfig _tutorialConfig;
        [SerializeField] private int _gridWidth = 5;
        [SerializeField] private int _gridHeight = 4;

        public UnitConfig StarterUnit => _starterUnit;
        public UnitConfig[] UnitTiers => _unitTiers;
        public ShopConfig ShopConfig => _shopConfig;
        public WaveConfig WaveConfig => _waveConfig;
        public TutorialConfig TutorialConfig => _tutorialConfig;
        public int GridWidth => _gridWidth;
        public int GridHeight => _gridHeight;
    }
}