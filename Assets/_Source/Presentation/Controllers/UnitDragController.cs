using Game.Presentation.Grid;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Presentation.Controllers
{
    public class UnitDragController : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private LayerMask _unitLayer;
        [SerializeField] private float _dragHeight = 0.5f;
        [SerializeField] private float _snapRadius = 0.6f;

        private GridView _gridView;
        private Transform _dragging;
        private Vector3 _dragStartPos;
        private CellView _originCell;
        private System.Func<CellView, CellView, bool> _onDrop;

        public void Init(System.Func<CellView, CellView, bool> onDrop, GridView gridView)
        {
            _onDrop = onDrop;
            _gridView = gridView;
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
                TryPickUp(mouse);

            if (_dragging != null && mouse.leftButton.isPressed)
                MoveDragged(mouse);

            if (_dragging != null && mouse.leftButton.wasReleasedThisFrame)
                Drop(mouse);
        }

        private void TryPickUp(Mouse mouse)
        {
            var ray = _camera.ScreenPointToRay(mouse.position.ReadValue());

            if (!Physics.Raycast(ray, out var hit, 100f, _unitLayer))
                return;

            _dragging = hit.transform;
            _dragStartPos = _dragging.position;
            _originCell = _gridView.WorldToCell(_dragStartPos);
        }

        private void MoveDragged(Mouse mouse)
        {
            var ray = _camera.ScreenPointToRay(mouse.position.ReadValue());
            var plane = new Plane(Vector3.up, Vector3.zero);

            if (plane.Raycast(ray, out var dist))
            {
                var point = ray.GetPoint(dist);
                _dragging.position = new Vector3(point.x, _dragHeight, point.z);
            }
        }

        private void Drop(Mouse mouse)
        {
            var ray = _camera.ScreenPointToRay(mouse.position.ReadValue());
            var plane = new Plane(Vector3.up, Vector3.zero);
            var success = false;
            CellView targetCell = null;

            if (plane.Raycast(ray, out var dist))
            {
                var dropPoint = ray.GetPoint(dist);
                targetCell = _gridView.WorldToCell(dropPoint);

                if (targetCell != null)
                {
                    var cellWorldPos = targetCell.transform.position;
                    var flatDist = Vector2.Distance(
                        new Vector2(dropPoint.x, dropPoint.z),
                        new Vector2(cellWorldPos.x, cellWorldPos.z));

                    if (flatDist > _snapRadius)
                        targetCell = null;
                }
            }

            if (targetCell != null && _originCell != null && targetCell != _originCell)
                success = _onDrop?.Invoke(_originCell, targetCell) ?? false;

            if (success)
            {
                if (_dragging != null)
                    _dragging.position = targetCell.transform.position;
            }
            else if (_dragging != null)
            {
                _dragging.position = _dragStartPos;
            }

            _dragging = null;
            _originCell = null;
        }
    }
}