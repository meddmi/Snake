using System;
using SnakeGame.Utils;

namespace SnakeGame.Data
{
    [Serializable]
    public class BoostersData
    {
        public event Action OnCollected;
        public int Collected;
        public void Collect()
        {
            Collected += 1;
            OnCollected.TryToCall();
        }
    }
}
