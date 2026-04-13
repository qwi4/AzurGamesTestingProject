using UnityEngine;
using Game.Domain.Enemies;
using Game.Presentation.Animation;

namespace Game.Presentation.Enemies
{
    public class EnemyView : MonoBehaviour
    {
        [SerializeField] private AnimationPlayer _animationPlayer;
        [SerializeField] private Renderer _renderer;
        [SerializeField] private float _deathDelay = 1.5f;

        private Enemy _enemy;

        public void Bind(Enemy enemy)
        {
            _enemy = enemy;
            _enemy.Died += OnDied;
            _animationPlayer.PlayIdle();
        }

        public void ApplyVisuals(float scale, Color tint)
        {
            transform.localScale = Vector3.one * scale;

            if (_renderer != null)
                _renderer.material.color = tint;
        }

        public void SyncPosition()
        {
            if (_enemy == null || !_enemy.IsAlive) return;

            var target = _enemy.Movement.Position;
            var direction = target - transform.position;

            transform.position = target;

            if (direction.sqrMagnitude > 0.001f)
                transform.forward = direction.normalized;
        }

        private void OnDied(Enemy enemy)
        {
            _animationPlayer.PlayDeath();
            Destroy(gameObject, _deathDelay);
        }

        private void OnDestroy()
        {
            if (_enemy != null)
                _enemy.Died -= OnDied;
        }
    }
}