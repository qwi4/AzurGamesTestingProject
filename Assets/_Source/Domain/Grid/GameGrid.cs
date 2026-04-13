namespace Game.Domain.Grid
{
    public class GameGrid
    {
        private readonly Cell[,] _cells;

        public int Width { get; }
        public int Height { get; }

        public GameGrid(int width, int height)
        {
            Width = width;
            Height = height;
            _cells = new Cell[width, height];

            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                _cells[x, y] = new Cell(x, y);
        }

        public Cell GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return null;

            return _cells[x, y];
        }

        public Cell FindEmptyCell()
        {
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                if (!_cells[x, y].IsOccupied)
                    return _cells[x, y];
            }

            return null;
        }

        public bool TryPlace(int x, int y, int unitId)
        {
            var cell = GetCell(x, y);

            if (cell == null || cell.IsOccupied)
                return false;

            cell.Place(unitId);
            return true;
        }

        public bool TryMove(int fromX, int fromY, int toX, int toY)
        {
            var from = GetCell(fromX, fromY);
            var to = GetCell(toX, toY);

            if (from == null || to == null) return false;
            if (!from.IsOccupied || to.IsOccupied) return false;

            var unitId = from.OccupantId.Value;
            from.Clear();
            to.Place(unitId);
            return true;
        }
    }
}