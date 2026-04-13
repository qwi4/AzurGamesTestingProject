using UnityEngine;

namespace Game.Presentation.Grid
{
    public class CellView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _highlight;

        private int _x;
        private int _y;

        public int X => _x;
        public int Y => _y;

        public void Init(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public void SetHighlight(bool active)
        {
            _highlight.enabled = active;
        }
    }
}