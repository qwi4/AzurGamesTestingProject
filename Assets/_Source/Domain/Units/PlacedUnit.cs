namespace Game.Domain.Units
{
    public class PlacedUnit
    {
        private readonly int _id;
        private readonly UnitStats _stats;
        private int _cellX;
        private int _cellY;

        public int Id => _id;
        public UnitStats Stats => _stats;
        public int Level => _stats.Level;
        public int CellX => _cellX;
        public int CellY => _cellY;

        public PlacedUnit(int id, UnitStats stats, int cellX, int cellY)
        {
            _id = id;
            _stats = stats;
            _cellX = cellX;
            _cellY = cellY;
        }

        public void MoveTo(int x, int y)
        {
            _cellX = x;
            _cellY = y;
        }
    }
}