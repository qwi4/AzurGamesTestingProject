using System;
using Game.Domain.Tutorial;
using Game.Domain.Economy;
using Game.Domain.Services;

namespace Game.Application.Tutorial
{
    public class TutorialFlowUseCase
    {
        private readonly TutorialState _tutorialState;
        private readonly Wallet _wallet;
        private readonly EnemyWaveService _waveService;
        private readonly int _coinsThreshold;
        private readonly int _killsRequired;
        private int _killCount;

        public event Action ShowShopRequested;
        public event Action PauseRequested;
        public event Action ResumeRequested;

        public TutorialFlowUseCase(TutorialState tutorialState, Wallet wallet, EnemyWaveService waveService,
            int coinsThreshold, int killsRequired)
        {
            _tutorialState = tutorialState;
            _wallet = wallet;
            _waveService = waveService;
            _coinsThreshold = coinsThreshold;
            _killsRequired = killsRequired;

            _wallet.BalanceChanged += OnBalanceChanged;
        }

        public void OnUnitPurchased()
        {
            if (!_tutorialState.IsActive) return;
            if (_tutorialState.CurrentStep != TutorialStepType.BuyUnit) return;

            _killCount = 0;
            _tutorialState.AdvanceTo(TutorialStepType.WaitForKills);
            _waveService.SetPaused(false);
            ResumeRequested?.Invoke();
        }

        public void OnEnemyKilled()
        {
            if (!_tutorialState.IsActive) return;
            if (_tutorialState.CurrentStep != TutorialStepType.WaitForKills) return;

            _killCount++;

            if (_killCount >= _killsRequired)
            {
                _waveService.SetPaused(true);
                PauseRequested?.Invoke();
                _tutorialState.AdvanceTo(TutorialStepType.MergeUnits);
            }
        }

        public void OnMergePerformed()
        {
            if (!_tutorialState.IsActive) return;
            if (_tutorialState.CurrentStep != TutorialStepType.MergeUnits) return;

            _tutorialState.AdvanceTo(TutorialStepType.Completed);
            _waveService.SetPaused(false);
            ResumeRequested?.Invoke();
        }

        private void OnBalanceChanged(int newBalance)
        {
            if (!_tutorialState.IsActive) return;
            if (_tutorialState.CurrentStep != TutorialStepType.WaitForCoins) return;

            if (newBalance >= _coinsThreshold)
            {
                _waveService.SetPaused(true);
                PauseRequested?.Invoke();
                ShowShopRequested?.Invoke();
                _tutorialState.AdvanceTo(TutorialStepType.BuyUnit);
            }
        }

        public void Dispose()
        {
            _wallet.BalanceChanged -= OnBalanceChanged;
        }
    }
}