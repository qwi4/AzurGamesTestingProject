using UnityEngine;

namespace Game.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "TutorialConfig", menuName = "Game/Tutorial Config")]
    public class TutorialConfig : ScriptableObject
    {
        [SerializeField] private int _coinsThreshold = 15;
        [SerializeField] private int _killsRequired = 2;

        public int KillsRequired => _killsRequired;
        public int CoinsThreshold => _coinsThreshold;
    }
}