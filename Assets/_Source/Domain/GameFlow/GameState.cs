using System;

namespace Game.Domain.GameFlow
{
    public enum GameResult
    {
        None,
        Victory,
        Defeat
    }

    public class GameState
    {
        private GameResult _result;

        public GameResult Result => _result;
        public bool IsFinished => _result != GameResult.None;

        public event Action<GameResult> GameFinished;

        public void Win()
        {
            if (IsFinished) return;

            _result = GameResult.Victory;
            GameFinished?.Invoke(_result);
        }

        public void Lose()
        {
            if (IsFinished) return;

            _result = GameResult.Defeat;
            GameFinished?.Invoke(_result);
        }
    }
}