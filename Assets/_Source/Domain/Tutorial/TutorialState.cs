using System;

namespace Game.Domain.Tutorial
{
    public class TutorialState
    {
        private TutorialStepType _currentStep;
        private bool _isActive;

        public TutorialStepType CurrentStep => _currentStep;
        public bool IsActive => _isActive;

        public event Action<TutorialStepType> StepChanged;
        public event Action Completed;

        public TutorialState()
        {
            _currentStep = TutorialStepType.WaitForCoins;
            _isActive = true;
        }

        public void AdvanceTo(TutorialStepType next)
        {
            if (!_isActive) return;

            _currentStep = next;

            if (_currentStep == TutorialStepType.Completed)
            {
                _isActive = false;
                Completed?.Invoke();
                return;
            }

            StepChanged?.Invoke(_currentStep);
        }
    }
}