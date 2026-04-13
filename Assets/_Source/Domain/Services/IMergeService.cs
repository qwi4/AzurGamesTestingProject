using Game.Domain.Units;

namespace Game.Domain.Services
{
    public interface IMergeService
    {
        bool CanMerge(PlacedUnit first, PlacedUnit second);
    }
}