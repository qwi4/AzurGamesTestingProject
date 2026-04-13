using Game.Domain.Grid;
using UnityEngine;

namespace Game.Presentation.Grid
{
    public class GridView : MonoBehaviour
    {
        [SerializeField] private CellView _cellPrefab;
        [SerializeField] private float _cellSize = 1.2f;
        [SerializeField] private Vector3 _origin;

        private CellView[,] _cellViews;

        public void Build(GameGrid grid)
        {
            _cellViews = new CellView[grid.Width, grid.Height];

            for (int x = 0; x < grid.Width; x++)
            for (int y = 0; y < grid.Height; y++)
            {
                var worldPos = _origin + new Vector3(x * _cellSize, 0f, y * _cellSize);
                var view = Instantiate(_cellPrefab, worldPos, Quaternion.identity, transform);
                view.Init(x, y);
                _cellViews[x, y] = view;
            }
        }

        public Vector3 CellToWorld(int x, int y)
        {
            return _origin + new Vector3(x * _cellSize, 0f, y * _cellSize);
        }

        public CellView WorldToCell(Vector3 worldPos)
        {
            var x = Mathf.RoundToInt((worldPos.x - _origin.x) / _cellSize);
            var y = Mathf.RoundToInt((worldPos.z - _origin.z) / _cellSize);

            if (x < 0 || x >= _cellViews.GetLength(0) || y < 0 || y >= _cellViews.GetLength(1))
                return null;

            return _cellViews[x, y];
        }
        
        public CellView GetCellView(int x, int y)
        {
            return _cellViews[x, y];
        }
    }
}