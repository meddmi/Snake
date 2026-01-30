using UnityEngine;

namespace SnakeGame.StaticData.Boosters
{
    public class BoosterConfig : ScriptableObject
    {
        public GameObject Prefab;

        public virtual BoosterType Type => BoosterType.None;
    }
}
