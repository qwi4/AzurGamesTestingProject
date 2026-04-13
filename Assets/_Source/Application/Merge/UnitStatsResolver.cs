using Game.Domain.Units;

namespace Game.Application.Merge
{
    public class UnitStatsResolver
    {
        private readonly UnitStats[] _tiers;

        public UnitStatsResolver(UnitStats[] tiers)
        {
            _tiers = tiers;
        }

        public UnitStats GetUpgradedStats(int currentLevel)
        {
            var nextLevel = currentLevel + 1;

            for (int i = 0; i < _tiers.Length; i++)
            {
                if (_tiers[i].Level == nextLevel)
                    return _tiers[i];
            }

            return null;
        }

        public UnitStats GetStats(int level)
        {
            for (int i = 0; i < _tiers.Length; i++)
            {
                if (_tiers[i].Level == level)
                    return _tiers[i];
            }

            return null;
        }
    }
}