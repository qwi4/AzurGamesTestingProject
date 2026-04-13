using System;
using UnityEngine;

namespace Game.Presentation.Units
{
    public class ArrowProjectile : MonoBehaviour
    {
        [SerializeField] private float _speed = 15f;
        [SerializeField] private TrailRenderer _trail;

        private Vector3 _target;
        private Action _onHit;
        private bool _launched;

        public void Launch(Vector3 from, Vector3 target, Action onHit)
        {
            transform.position = from;
            _target = target;
            _onHit = onHit;
            _launched = true;

            var direction = (_target - from).normalized;

            if (direction.sqrMagnitude > 0.001f)
                transform.forward = direction;
        }

        private void Update()
        {
            if (!_launched) return;

            var step = _speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, _target, step);

            if (Vector3.SqrMagnitude(transform.position - _target) < 0.01f)
            {
                _launched = false;
                _onHit?.Invoke();
                Destroy(gameObject);
            }
        }
    }
}