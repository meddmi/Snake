using UnityEngine;

namespace SnakeGame.StaticData.Boosters
{
    [CreateAssetMenu(fileName = "ModifySpeedBooster", menuName = "Static Data/Boosters/ModifySpeedBooster")]
    public class ModifySpeed : BoosterConfig
    {
        public override BoosterType Type => BoosterType.ModifySpeed;
        public float Value;
        public float Duration;

    }
}
