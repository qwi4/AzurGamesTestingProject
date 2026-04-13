using System;
using UnityEngine;

namespace Game.Presentation.UI
{
    public class FlyingCoin : MonoBehaviour
    {
        [SerializeField] private float _flyDuration = 0.6f;
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private RectTransform _rectTransform;
        private Vector2 _from;
        private Vector2 _to;
        private float _elapsed;
        private float _delay;
        private bool _isFlying;
        private Action _onComplete;

        public void Launch(Vector2 from, Vector2 to, float delay, Action onComplete)
        {
            _rectTransform = GetComponent<RectTransform>();
            _from = from;
            _to = to;
            _delay = delay;
            _onComplete = onComplete;
            _elapsed = 0f;
            _isFlying = false;
            _rectTransform.anchoredPosition = _from;
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;

            if (!_isFlying)
            {
                if (_elapsed >= _delay)
                {
                    _isFlying = true;
                    _elapsed = 0f;
                }

                return;
            }

            var t = _curve.Evaluate(Mathf.Clamp01(_elapsed / _flyDuration));
            _rectTransform.anchoredPosition = Vector2.Lerp(_from, _to, t);

            if (_elapsed >= _flyDuration)
            {
                _onComplete?.Invoke();
                Destroy(gameObject);
            }
        }
    }
}