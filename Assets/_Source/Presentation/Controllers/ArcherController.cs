using System.Collections.Generic;
using UnityEngine;
using Game.Domain.Enemies;
using Game.Domain.Units;
using Game.Application.Combat;
using Game.Presentation.Units;

namespace Game.Presentation.Controllers
{
    public class ArcherController : MonoBehaviour
    {
        [SerializeField] private ArcherView _view;
        [SerializeField] private float _rotationSpeed = 10f;
        [SerializeField] private float _shootTimeFraction = 0.5f;

        private PlacedUnit _placedUnit;
        private AttackUseCase _attackUseCase;
        private CooldownTracker _cooldownTracker;
        private IReadOnlyList<Enemy> _enemies;
        private bool _paused;
        private bool _initialized;
        private Enemy _currentTarget;
        private bool _waitingForShot;
        private float _shootDelay;
        private float _shootElapsed;

        public ArcherView View => _view;

        public void Init(AttackUseCase attackUseCase, IReadOnlyList<Enemy> enemies)
        {
            _attackUseCase = attackUseCase;
            _enemies = enemies;
            _cooldownTracker = new CooldownTracker();
            _cooldownTracker.Reset(0.5f);
            _shootDelay = _view.AttackDuration * _shootTimeFraction;
            _initialized = true;
            _view.PlayIdle();
        }

        public void BindPlacedUnit(PlacedUnit placedUnit)
        {
            _placedUnit = placedUnit;
        }

        public void SetPaused(bool paused)
        {
            _paused = paused;
        }

        private void Update()
        {
            if (!_initialized || _paused || _placedUnit == null) return;

            RotateTowardsTarget();

            if (_waitingForShot)
            {
                _shootElapsed += Time.deltaTime;

                if (_shootElapsed >= _shootDelay)
                {
                    _waitingForShot = false;
                    LaunchArrow();
                }

                return;
            }

            _cooldownTracker.Tick(Time.deltaTime);

            if (!_cooldownTracker.IsReady)
                return;

            var target = _attackUseCase.FindTarget(_enemies);

            if (target == null)
                return;

            _currentTarget = target;
            _attackUseCase.ReserveDamage(target, _placedUnit.Stats.Damage);
            _view.PlayAttack();
            _cooldownTracker.Reset(_placedUnit.Stats.AttackCooldown);
            _waitingForShot = true;
            _shootElapsed = 0f;
        }

        private void LaunchArrow()
        {
            if (_currentTarget == null || !_currentTarget.IsAlive)
            {
                if (_currentTarget != null)
                    _attackUseCase.ReleaseDamage(_currentTarget, _placedUnit.Stats.Damage);

                return;
            }

            var targetPos = _currentTarget.Movement.Position;
            var capturedTarget = _currentTarget;
            var damage = _placedUnit.Stats.Damage;

            var arrow = _view.SpawnArrow();
            arrow.Launch(_view.ShootOrigin, targetPos, () =>
            {
                _attackUseCase.ReleaseDamage(capturedTarget, damage);

                if (capturedTarget.IsAlive)
                    _attackUseCase.ApplyDamage(damage, capturedTarget);
            });
        }

        private void RotateTowardsTarget()
        {
            if (_currentTarget == null || !_currentTarget.IsAlive)
            {
                _currentTarget = FindClosestAlive();

                if (_currentTarget == null)
                    return;
            }

            var targetPos = _currentTarget.Movement.Position;
            var direction = targetPos - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                return;

            var targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime);
        }

        private Enemy FindClosestAlive()
        {
            Enemy closest = null;
            var minDist = float.MaxValue;

            for (int i = 0; i < _enemies.Count; i++)
            {
                var enemy = _enemies[i];

                if (!enemy.IsAlive)
                    continue;

                var dist = (enemy.Movement.Position - transform.position).sqrMagnitude;

                if (dist < minDist)
                {
                    minDist = dist;
                    closest = enemy;
                }
            }

            return closest;
        }
    }
}