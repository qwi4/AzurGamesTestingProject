using UnityEngine;
using Game.Presentation.Animation;

namespace Game.Presentation.Units
{
    public class ArcherView : MonoBehaviour
    {
        [SerializeField] private AnimationPlayer _animationPlayer;
        [SerializeField] private Transform _shootPoint;
        [SerializeField] private ArrowProjectile _arrowPrefab;

        public Vector3 ShootOrigin => _shootPoint != null ? _shootPoint.position : transform.position;

        public float AttackDuration => _animationPlayer.GetClipLength("Attack");

        public void PlayIdle() => _animationPlayer.PlayIdle();
        public void PlayAttack() => _animationPlayer.PlayAttack();
        public void PlayDeath() => _animationPlayer.PlayDeath();
        public void PlayVictory() => _animationPlayer.PlayVictory();

        public ArrowProjectile SpawnArrow()
        {
            return Instantiate(_arrowPrefab, ShootOrigin, Quaternion.identity);
        }
    }
}