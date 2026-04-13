using UnityEngine;

namespace Game.Presentation.Enemies
{
    public class WaypointPath : MonoBehaviour
    {
        [SerializeField] private Transform[] _points;
        [SerializeField] private int _attackZoneIndex = 2;

        public int AttackZoneIndex => _attackZoneIndex;

        public Vector3[] GetPositions()
        {
            var positions = new Vector3[_points.Length];

            for (int i = 0; i < _points.Length; i++)
                positions[i] = _points[i].position;

            return positions;
        }

        private void OnDrawGizmos()
        {
            if (_points == null || _points.Length < 2) return;

            Gizmos.color = Color.yellow;

            for (int i = 0; i < _points.Length - 1; i++)
                Gizmos.DrawLine(_points[i].position, _points[i + 1].position);

            if (_attackZoneIndex < _points.Length)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(_points[_attackZoneIndex].position, 0.5f);
            }
        }
    }
}