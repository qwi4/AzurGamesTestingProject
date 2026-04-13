using TMPro;
using UnityEngine;

namespace Game.Presentation.UI
{
    public class TutorialOverlayView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _dimBackground;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField] private float _fadeDuration = 0.3f;

        private float _fadeTarget;
        private float _fadeCurrent;
        private bool _fading;

        public void Show(string message, RectTransform target)
        {
            gameObject.SetActive(true);
            _hintText.text = message;

            _fadeTarget = 1f;
            _fading = true;
        }

        public void Hide()
        {
            _fadeTarget = 0f;
            _fading = true;
        }

        private void Update()
        {
            if (!_fading) return;

            _fadeCurrent = Mathf.MoveTowards(_fadeCurrent, _fadeTarget, Time.deltaTime / _fadeDuration);
            _dimBackground.alpha = _fadeCurrent * 0.7f;
            _hintText.alpha = _fadeCurrent;

            if (Mathf.Approximately(_fadeCurrent, _fadeTarget))
            {
                _fading = false;

                if (_fadeTarget == 0f)
                    gameObject.SetActive(false);
            }
        }
    }
}