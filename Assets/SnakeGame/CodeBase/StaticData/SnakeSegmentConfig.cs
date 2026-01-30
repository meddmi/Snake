using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SnakeGame.StaticData
{
    [Serializable]
    public class SnakeSegmentConfig
    {
        public SnakeSegmentType Type;
        public GameObject Prefab;
    }
}
