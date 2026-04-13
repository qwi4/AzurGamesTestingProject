using System.Collections;
using UnityEngine;

namespace Game.Presentation.Animation
{
    public class AnimationPlayer : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Animation _animation;

        private bool _hasAnimation;
        private Coroutine _returnToIdle;

        private void Awake()
        {
            _hasAnimation = _animation != null;
        }

        public float GetClipLength(string clipName)
        {
            if (!_hasAnimation) return 0f;

            var clip = _animation.GetClip(clipName);
            return clip != null ? clip.length : 0f;
        }

        public void PlayIdle()
        {
            TryPlay("Idle");
        }

        public void PlayAttack()
        {
            if (!_hasAnimation) return;

            if (_returnToIdle != null)
                StopCoroutine(_returnToIdle);

            if (_animation.GetClip("Attack") == null) return;

            _animation.Play("Attack");
            _returnToIdle = StartCoroutine(WaitAndPlayIdle("Attack"));
        }

        public void PlayDeath()
        {
            if (_returnToIdle != null)
                StopCoroutine(_returnToIdle);

            TryPlay("Death");
        }

        public void PlayVictory()
        {
            if (_returnToIdle != null)
                StopCoroutine(_returnToIdle);

            TryPlay("Victory");
        }

        private void TryPlay(string clipName)
        {
            if (!_hasAnimation) return;

            if (_animation.GetClip(clipName) != null)
                _animation.Play(clipName);
        }

        private IEnumerator WaitAndPlayIdle(string clipName)
        {
            var clip = _animation.GetClip(clipName);

            if (clip != null)
                yield return new WaitForSeconds(clip.length);

            TryPlay("Idle");
            _returnToIdle = null;
        }
    }
}