using UnityEngine;

namespace SnakeGame.Logic.Screen
{
    public class BorderProvider : MonoBehaviour
    {
        [field: SerializeField] public Transform TopBorder { get; private set; }
        [field: SerializeField] public Transform DownBorder { get; private set; }
        [field: SerializeField] public Transform LeftBorder { get; private set; }
        [field: SerializeField] public Transform RightBorder { get; private set; }
        public Bounds Bounds { get; set; }

        public Vector2Int GetOppositeBorder(Vector3 position)
        {
            if (position.y >= TopBorder.position.y)
                return new Vector2Int(Mathf.RoundToInt(position.x), Mathf.RoundToInt(DownBorder.position.y));
            if (position.y <= DownBorder.position.y)
                return new Vector2Int(Mathf.RoundToInt(position.x), Mathf.RoundToInt(TopBorder.position.y));
            if (position.x >= RightBorder.position.x)
                return new Vector2Int(Mathf.RoundToInt(LeftBorder.position.x), Mathf.RoundToInt(position.y));
            if (position.x <= LeftBorder.position.x)
                return new Vector2Int(Mathf.RoundToInt(RightBorder.position.x), Mathf.RoundToInt(position.y));

            return new Vector2Int(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));
        }
    }
}
