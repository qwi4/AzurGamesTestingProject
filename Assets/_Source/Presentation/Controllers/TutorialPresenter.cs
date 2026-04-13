using UnityEngine;
using Game.Domain.Tutorial;
using Game.Application.Tutorial;
using Game.Presentation.Units;
using Game.Presentation.UI;

namespace Game.Presentation.Controllers
{
    public class TutorialPresenter : MonoBehaviour
    {
        [SerializeField] private TutorialOverlayView _overlayView;
        [SerializeField] private RectTransform _shopButtonRect;
        [SerializeField] private ShopButtonView _shopButtonView;
        [SerializeField] private string _buyHint = "Buy an archer!";
        [SerializeField] private string _mergeHint = "Drag one archer onto another to merge!";
        [SerializeField] private Vector2 _shopCenterPosition;
        [SerializeField] private Vector2 _shopSidePosition;

        private TutorialState _tutorialState;
        private TutorialFlowUseCase _tutorialFlow;
        private UnitFactory _unitFactory;

        public void Init(TutorialState tutorialState, TutorialFlowUseCase tutorialFlow, UnitFactory unitFactory)
        {
            _tutorialState = tutorialState;
            _tutorialFlow = tutorialFlow;
            _unitFactory = unitFactory;

            _tutorialState.StepChanged += OnStepChanged;
            _tutorialState.Completed += OnCompleted;
            _tutorialFlow.PauseRequested += OnPauseRequested;
            _tutorialFlow.ResumeRequested += OnResumeRequested;
            _tutorialFlow.ShowShopRequested += OnShowShopRequested;

            _overlayView.gameObject.SetActive(false);
            _shopButtonView.gameObject.SetActive(false);
        }

        private void OnStepChanged(TutorialStepType step)
        {
            switch (step)
            {
                case TutorialStepType.BuyUnit:
                    _overlayView.Show(_buyHint, _shopButtonRect);
                    break;

                case TutorialStepType.WaitForKills:
                    _overlayView.Hide();
                    _shopButtonView.gameObject.SetActive(false);
                    break;

                case TutorialStepType.MergeUnits:
                    _shopButtonView.gameObject.SetActive(false);
                    _overlayView.Show(_mergeHint, null);
                    break;
            }
        }

        private void OnShowShopRequested()
        {
            _shopButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
            _shopButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
            _shopButtonRect.anchoredPosition = _shopCenterPosition;
            _shopButtonView.gameObject.SetActive(true);
        }

        private void OnCompleted()
        {
            _overlayView.Hide();
            _shopButtonRect.anchorMin = new Vector2(1f, 0.5f);
            _shopButtonRect.anchorMax = new Vector2(1f, 0.5f);
            _shopButtonRect.pivot = new Vector2(1f, 0.5f);
            _shopButtonRect.anchoredPosition = _shopSidePosition;
            _shopButtonView.gameObject.SetActive(true);
        }

        private void OnPauseRequested()
        {
            _unitFactory.SetAllPaused(true);
        }

        private void OnResumeRequested()
        {
            _unitFactory.SetAllPaused(false);
            _overlayView.Hide();
        }

        private void OnDestroy()
        {
            if (_tutorialState != null)
            {
                _tutorialState.StepChanged -= OnStepChanged;
                _tutorialState.Completed -= OnCompleted;
            }

            if (_tutorialFlow != null)
            {
                _tutorialFlow.PauseRequested -= OnPauseRequested;
                _tutorialFlow.ResumeRequested -= OnResumeRequested;
                _tutorialFlow.ShowShopRequested -= OnShowShopRequested;
            }
        }
    }
}