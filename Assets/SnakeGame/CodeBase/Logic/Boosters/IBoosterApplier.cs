using System;

namespace SnakeGame.Logic.Boosters
{
    public interface IBoosterApplier : IDisposable
    {
        void Apply();
    }
}