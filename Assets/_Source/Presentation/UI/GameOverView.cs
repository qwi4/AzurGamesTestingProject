using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Game.Domain.GameFlow;

namespace Game.Presentation.UI
{
    public class GameOverView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private Button _downloadButton;
        [SerializeField] private Button _backButton;
        [SerializeField] private string _victoryMessage = "Victory!";
        [SerializeField] private string _defeatMessage = "Defeat!";
        [SerializeField] private float _fadeDuration = 0.5f;

        private float _fadeTarget;
        private float _fadeCurrent;
        private bool _fading;
        private System.Action _onClicked;

        public void Show(GameResult result, System.Action onClicked)
        {
            _onClicked = onClicked;
            gameObject.SetActive(true);

            _resultText.text = result == GameResult.Victory ? _victoryMessage : _defeatMessage;

            _downloadButton.onClick.AddListener(() => _onClicked?.Invoke());
            _backButton.onClick.AddListener(() => _onClicked?.Invoke());

            _fadeTarget = 1f;
            _fading = true;
        }

        private void Update()
        {
            if (!_fading) return;

            _fadeCurrent = Mathf.MoveTowards(_fadeCurrent, _fadeTarget, Time.deltaTime / _fadeDuration);
            _canvasGroup.alpha = _fadeCurrent;

            if (Mathf.Approximately(_fadeCurrent, _fadeTarget))
                _fading = false;
        }

        private void OnDestroy()
        {
            _downloadButton.onClick.RemoveListener(() => _onClicked?.Invoke());
            _backButton.onClick.RemoveListener(() => _onClicked?.Invoke());
        }
    }
}