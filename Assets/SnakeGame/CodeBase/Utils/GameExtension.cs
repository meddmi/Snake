using SnakeGame.Data.Snake;
using UnityEngine;

namespace SnakeGame.Utils
{
    public static class GameExtenstion
    {
        public static Vector2 ToVector2(this Position position) =>
            new Vector2(position.X, position.Y);
        
        public static Position ToPosition(this Vector2Int vector) =>
            new Position(vector.x, vector.y);
    }
}
