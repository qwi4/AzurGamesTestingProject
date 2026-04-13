using System;
using Game.Domain.GameFlow;

namespace Game.Application.GameFlow
{
    public class CtaUseCase
    {
        private readonly GameState _gameState;

        public event Action CtaTriggered;

        public CtaUseCase(GameState gameState)
        {
            _gameState = gameState;
        }

        public void OnScreenClicked()
        {
            if (!_gameState.IsFinished) return;

            CtaTriggered?.Invoke();
        }
    }
}