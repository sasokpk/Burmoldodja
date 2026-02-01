using C3.Core;
using System;
namespace C3.Game
{
    /// <summary>
    /// Состояние и логика игры
    /// </summary>
    public class GameLogic
    {
        private int _score = 0;
        private int _life = GameConstants.MaxLife;
        private int _combo = 0;
        private float _accuracy = 100f;
        private float _accSum = 0f;
        private int _accCount = 0;
        private GameState _state = GameState.Playing;
        private string _lastHitResult = "None";
        private Action _onGameOver;

        public int Score => _score;
        public int Life => _life;
        public int Combo => _combo;
        public float Accuracy => _accuracy;
        public GameState State => _state;
        public string LastHitResult => _lastHitResult;

        public GameLogic(Action onGameOver = null)
        {
            _onGameOver = onGameOver;
        }

        public void ApplyHit(HitResult result)
        {
            _score += ScoreCalculator.GetScoreValue(result);

            _accSum += ScoreCalculator.GetAccuracyWeight(result);
            _accCount++;
            _accuracy = (_accSum / _accCount) * 100f;

            int lifeDelta = ScoreCalculator.GetLifeDelta(result);
            _life += lifeDelta;
            _life = Math.Clamp(_life, 0, GameConstants.MaxLife);

            if (result == HitResult.Miss)
                _combo = 0;
            else
                _combo++;

            _lastHitResult = result.ToString();

            if (_life <= 0 && LastHitResult == "Miss")
                TriggerGameOver();
        }

        public void TriggerGameOver()
        {
            if (_state == GameState.GameOver)
                return;

            _state = GameState.GameOver;
            _onGameOver?.Invoke();
            Console.WriteLine("GAME OVER");
        }

        public void Reset()
        {
            _score = 0;
            _life = GameConstants.MaxLife;
            _combo = 0;
            _accuracy = 100f;
            _accSum = 0f;
            _accCount = 0;
            _state = GameState.Playing;
            _lastHitResult = "None";
        }
    }
}
