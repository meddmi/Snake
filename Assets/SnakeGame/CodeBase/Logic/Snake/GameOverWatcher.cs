using System.Security.Cryptography;
using SnakeGame.Data;
using SnakeGame.Data.Snake;
using UnityEngine;

namespace SnakeGame.Logic.Snake
{
    public class GameOverWatcher : MonoBehaviour
    {
        private TriggerObserver _observer;
        private SnakeModel _snakeModel;
        private GameOverHandler _gameOverHandler;

        public void Construct(SnakeModel snakeModel, TriggerObserver observer, GameOverHandler gameOverHandler)
        {
            _snakeModel = snakeModel;
            _observer = observer;
            _gameOverHandler = gameOverHandler;
            _observer.OnTriggerEnter += HandleCollision;
        }

        private void OnDestroy()
        {
            if(_observer != null)
                _observer.OnTriggerEnter -= HandleCollision;
        }

        private void HandleCollision(Collider2D other)
        {
            if (other.gameObject.CompareTag(Tags.SnakeTag) ||
                (!_snakeModel.IsCanMoveThroughBorder && other.gameObject.CompareTag(Tags.BorderTag)))
            {
                _gameOverHandler.ShowResult();
                Destroy(gameObject);
            }
        }
    }
}
