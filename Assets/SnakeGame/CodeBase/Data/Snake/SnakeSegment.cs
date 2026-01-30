using System;

namespace SnakeGame.Data.Snake
{
    [Serializable]
    public struct SnakeSegment
    {
        public Position Position;

        public SnakeSegment(Position position)
        {
            Position = position;
        }
    }
}
