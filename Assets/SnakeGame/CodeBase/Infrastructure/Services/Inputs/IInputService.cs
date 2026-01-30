using UnityEngine;

namespace SnakeGame.Infrastructure.Services.Inputs
{
    public interface IInputService : IService
    {
        Vector2Int Axis { get; }
    }
}