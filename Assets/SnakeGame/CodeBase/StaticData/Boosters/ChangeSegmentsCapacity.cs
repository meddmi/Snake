using UnityEngine;

namespace SnakeGame.StaticData.Boosters
{
    [CreateAssetMenu(fileName = "ChangeSegmentsCapacityBooster", menuName = "Static Data/Boosters/ChangeSegmentsCapacityBooster")]
    public class ChangeSegmentsCapacity : BoosterConfig
    {
        public override BoosterType Type => BoosterType.ChangeSegmentsCapacity;
        public int Value;
    }
}
