using Game.Domain.Units;

namespace Game.Domain.Services
{
    public class MergeService : IMergeService
    {
        public bool CanMerge(PlacedUnit first, PlacedUnit second)
        {
            if (first == null || second == null) return false;
            if (first.Id == second.Id) return false;

            return first.Level == second.Level;
        }
    }
}