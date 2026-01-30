namespace SnakeGame.Data.Snake
{
    public struct Position
    {
        public int X;
        public int Y;

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() =>
            $"{{X:{X}, Y:{Y}}}";
    }
}
