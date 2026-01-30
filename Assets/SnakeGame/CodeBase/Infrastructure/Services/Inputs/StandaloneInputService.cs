using UnityEngine;

namespace SnakeGame.Infrastructure.Services.Inputs
{
    internal class StandaloneInputService : IInputService
    {
        public Vector2Int Axis => UnityInputAxis();
        
        protected static Vector2Int UnityInputAxis() =>
            new(GetAxisX(), GetAxisY());

        protected static int GetAxisX() =>
            Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)
                ? 1
                : Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)
                    ? -1
                    : 0;

        protected static int GetAxisY() =>
            Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)
                ? 1
                : Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)
                    ? -1
                    : 0;
    }
}