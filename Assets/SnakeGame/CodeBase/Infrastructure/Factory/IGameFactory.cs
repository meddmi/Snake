using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Services;
using SnakeGame.Logic.Boosters;
using SnakeGame.Logic.HUD;
using SnakeGame.StaticData;
using UnityEngine;

namespace SnakeGame.Infrastructure.Factory
{
    public interface IGameFactory : IService
    {
        GameObject CreateSnake(SnakeModel snakeModel);
        GameObject CreateSnakeSegment(SnakeSegmentType type, Vector2 at, Transform parent, bool isHead);
        Booster CreateBooster(Vector2 at);
        HUD CreateHUD();
        BoosterSpawner CreateBoosterSpawner();
    }
}
