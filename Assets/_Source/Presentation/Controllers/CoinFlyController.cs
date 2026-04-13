using System.Collections.Generic;
using UnityEngine;
using Game.Domain.Enemies;
using Game.Application.Economy;
using Game.Presentation.Enemies;
using Game.Presentation.UI;

namespace Game.Presentation.Controllers
{
    public class CoinFlyController : MonoBehaviour
    {
        [SerializeField] private FlyingCoin _coinPrefab;
        [SerializeField] private RectTransform _walletIcon;
        [SerializeField] private Camera _gameCamera;
        [SerializeField] private Canvas _canvas;
        [SerializeField] private int _coinsPerDrop = 5;
        [SerializeField] private float _spreadRadius = 40f;
        [SerializeField] private float _spawnInterval = 0.08f;
        [SerializeField] private float _flyDelay = 0.4f;

        private CollectRewardUseCase _collectRewardUseCase;
        private Dictionary<Enemy, EnemyView> _enemyViewMap;
        private RectTransform _canvasRect;

        public void Bind(CollectRewardUseCase collectRewardUseCase, IReadOnlyList<Enemy> enemies, IReadOnlyList<EnemyView> views)
        {
            _collectRewardUseCase = collectRewardUseCase;
            _collectRewardUseCase.RewardCollected += OnRewardCollected;
            _canvasRect = _canvas.transform as RectTransform;

            _enemyViewMap = new Dictionary<Enemy, EnemyView>();

            for (int i = 0; i < enemies.Count; i++)
                _enemyViewMap[enemies[i]] = views[i];
        }

        private void OnRewardCollected(int amount, Enemy enemy)
        {
            if (!_enemyViewMap.TryGetValue(enemy, out var view))
                return;

            var uiCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : _canvas.worldCamera;

            var screenPos = _gameCamera.WorldToScreenPoint(view.transform.position);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect,
                screenPos,
                uiCamera,
                out var startLocal
            );

            var walletScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, _walletIcon.position);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRect,
                walletScreenPos,
                uiCamera,
                out var endLocal
            );

            for (int i = 0; i < _coinsPerDrop; i++)
            {
                var coin = Instantiate(_coinPrefab, _canvasRect);
                var offset = Random.insideUnitCircle * _spreadRadius;
                var from = startLocal + offset;
                var delay = _flyDelay + _spawnInterval * i;

                coin.Launch(from, endLocal, delay, null);
            }
        }

        private void OnDestroy()
        {
            if (_collectRewardUseCase != null)
                _collectRewardUseCase.RewardCollected -= OnRewardCollected;
        }
    }
}