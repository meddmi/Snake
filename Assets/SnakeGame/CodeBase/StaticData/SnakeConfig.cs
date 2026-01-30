using UnityEngine;

namespace SnakeGame.StaticData
{
    [CreateAssetMenu(fileName = "SnakeConfig", menuName = "Static Data/SnakeConfig")]
    public class SnakeConfig : ScriptableObject
    {
        [field: SerializeField] public float BaseSpeed { get; private set; } = 20f;
        [field: SerializeField] public int InitialSize { get; private set; } = 4;
        [field: SerializeField] public bool IsCanMoveThroughBorder { get; private set; } = true;
        [field: SerializeField] public GameObject BasePrefab { get; private set; }
        [field: SerializeField] public SnakeSegmentConfig[] SegmentsConfig { get; private set; }
    }
}
