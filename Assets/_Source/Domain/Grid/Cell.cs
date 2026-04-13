namespace Game.Domain.Grid
{
    public class Cell
    {
        public int X { get; }
        public int Y { get; }
        public bool IsOccupied => OccupantId.HasValue;
        public int? OccupantId { get; private set; }

        public Cell(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Place(int unitId)
        {
            OccupantId = unitId;
        }

        public void Clear()
        {
            OccupantId = null;
        }
    }
}