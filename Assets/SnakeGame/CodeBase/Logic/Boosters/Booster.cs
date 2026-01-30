using System;
using SnakeGame.StaticData.Boosters;
using SnakeGame.Utils;
using UnityEngine;

namespace SnakeGame.Logic.Boosters
{
    public class Booster : MonoBehaviour
    {
        public event Action OnDestroyEvent;
        public BoosterConfig Config { get; private set; }

        public void Construct(BoosterConfig config)
        {
            Config = config;
        }

        public void Destroy()
        {
            OnDestroyEvent.TryToCall();
            Destroy(gameObject);
        }
    }
}
