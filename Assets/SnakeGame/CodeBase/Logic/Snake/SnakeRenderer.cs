using System.Collections.Generic;
using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Factory;
using SnakeGame.StaticData;
using SnakeGame.Utils;
using UnityEngine;

namespace SnakeGame.Logic.Snake
{
    public class SnakeRenderer : MonoBehaviour
    {
        private readonly List<GameObject> _segments = new();
        private IGameFactory _gameFactory;
        private SnakeModel _snakeModel;

        public GameObject Head => _segments[0];
        
        public void Construct(SnakeModel snakeModel, IGameFactory gameFactory)
        {
            _gameFactory = gameFactory;
            _snakeModel = snakeModel;
            CreateSegments();

            _snakeModel.OnSegmentsUpdated += HandleSegmentsUpdated;
        }

        private void OnDestroy()
        {
            if(_snakeModel != null)
                _snakeModel.OnSegmentsUpdated -= HandleSegmentsUpdated;
        }

        private void HandleSegmentsUpdated()
        {
            ManageSegmentsDifference();
            UpdateSegmentPositions();
        }

        private void CreateSegments()
        {
            while (_segments.Count < _snakeModel.Segments.Count)
            {
                CreateSegment(_snakeModel.Segments[_segments.Count], SnakeSegmentType.Basic, _segments.Count == 0);
            }
        }

        private void CreateSegment(SnakeSegment segment, SnakeSegmentType segmentType, bool isHead)
        {
            GameObject segmentRenderer = _gameFactory.CreateSnakeSegment(segmentType,
                segment.Position.ToVector2(), transform, isHead);
            _segments.Add(segmentRenderer);
        }

        private void UpdateSegmentPositions()
        {
            for (int i = 0; i < _segments.Count; i++)
                _segments[i].transform.position = _snakeModel.Segments[i].Position.ToVector2();
        }

        private void ManageSegmentsDifference()
        {
            if (_segments.Count > _snakeModel.Segments.Count)
            {
                RemoveSegments(_segments.Count - _snakeModel.Segments.Count);
            }
            else if (_segments.Count < _snakeModel.Segments.Count)
            {
                CreateSegments();
            }
        }

        private void RemoveSegments(int segmentsDifference)
        {
            while (segmentsDifference > 0)
            {
                int segmentIndex = _segments.Count - 1;
                Destroy(_segments[segmentIndex]);
                _segments.RemoveAt(_segments.Count - 1);
                segmentsDifference--;
            }
        }
    }
}