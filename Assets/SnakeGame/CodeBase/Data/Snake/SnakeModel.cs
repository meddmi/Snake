using System;
using System.Collections.Generic;
using SnakeGame.Utils;
using UnityEngine;

namespace SnakeGame.Data.Snake
{
    [Serializable]
    public class SnakeModel
    {
        public event Action OnSegmentsUpdated;
        
        public List<SnakeSegment> Segments;
        public Position MoveDirection;
        public float Speed;
        public bool IsCanMoveThroughBorder;

        public void UpdateSegments(List<SnakeSegment> segments)
        {
            Segments = segments;
            OnSegmentsUpdated.TryToCall();
        }
    }
}
