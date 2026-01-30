using UnityEngine;

namespace SnakeGame.StaticData.Boosters
{
    [CreateAssetMenu(fileName = "ReverseDirectionBooster", menuName = "Static Data/Boosters/ReverseDirectionBooster")]
    public class ReverseDirection : BoosterConfig
    {
        public override BoosterType Type => BoosterType.ReverseDirection;
    }
}