using System.Collections.Generic;
using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Factory;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SnakeGame.Logic.Boosters
{
    public class BoosterSpawner : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D spawnZone;
        private IGameFactory _gameFactory;
        private SnakeModel _snakeModel;
        private Booster _activeBooster;

        public void Construct(IGameFactory gameFactory, SnakeModel snakeModel)
        {
            _gameFactory = gameFactory;
            _snakeModel = snakeModel;
            
            SpawnBooster();
        }

        private void OnDestroy()
        {
            CleanActiveBooster();
            if(_activeBooster != null)
                Destroy(_activeBooster.gameObject);
        }

        private void SpawnBooster()
        {
            CleanActiveBooster();
            _activeBooster = _gameFactory.CreateBooster(GetRandomPosition());
            _activeBooster.OnDestroyEvent += SpawnBooster;
        }

        private void CleanActiveBooster()
        {
            if(_activeBooster != null)
                _activeBooster.OnDestroyEvent -= SpawnBooster;
        }

        private Vector2 GetRandomPosition()
        {
            Bounds bounds = spawnZone.bounds;

            int x = Mathf.RoundToInt(Random.Range(bounds.min.x, bounds.max.x));
            int y = Mathf.RoundToInt(Random.Range(bounds.min.y, bounds.max.y));

            while (IsPositionOccupied(x, y, _snakeModel.Segments))
            {
                x++;
                if (x > bounds.max.x)
                {
                    x = Mathf.RoundToInt(bounds.min.x);
                    y++;

                    if (y > bounds.max.y)
                    {
                        y = Mathf.RoundToInt(bounds.min.y);
                    }
                }
            }

            return new Vector2(x, y);
        }

        private static bool IsPositionOccupied(int x, int y, List<SnakeSegment> snakeSegments)
        {
            for (int i = 0; i < snakeSegments.Count; i++)
            {
                if (snakeSegments[i].Position.X == x &&
                    snakeSegments[i].Position.Y == y) {
                    return true;
                }
            }

            return false;
        }
    }
}