using System.Collections.Generic;
using System.Linq;
using SnakeGame.Data;
using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Services.Inputs;
using SnakeGame.Logic.Screen;
using SnakeGame.Utils;
using UnityEngine;

namespace SnakeGame.Logic.Snake
{
    public class SnakeMovement : MonoBehaviour
    {
        private IInputService _inputService;
        private SnakeModel _snakeModel;
        private TriggerObserver _triggerObserver;
        private float _nextUpdateTime;

        public void Construct(IInputService inputService, SnakeModel snakeModel, TriggerObserver observer)
        {
            _inputService = inputService;
            _snakeModel = snakeModel;
            _triggerObserver = observer;
            CalculateNextMoveTime();

            _triggerObserver.OnTriggerEnter += CheckBordersCollision;
        }

        private void OnDestroy() =>
            _triggerObserver.OnTriggerEnter -= CheckBordersCollision;

        private void Update()
        {
            Vector2Int input = FilterInput(_inputService.Axis);

            if (input != Vector2Int.zero)
                _snakeModel.MoveDirection = input.ToPosition();
        }

        private Vector2Int FilterInput(Vector2Int input)
        {
            Position direction = _snakeModel.MoveDirection;
            if (Mathf.Abs(direction.X - input.x) > 1)
                input.x = 0;
            if (Mathf.Abs(direction.Y - input.y) > 1)
                input.y = 0;
            return input;
        }

        private void FixedUpdate()
        {
            if (IsNeedsDoNextMove())
            {
                CalculateSegmentsPosition();
                CalculateNextMoveTime();
            }
        }

        private void CalculateNextMoveTime() =>
            _nextUpdateTime = Time.time + (1f / Mathf.Max(1, _snakeModel.Speed));

        private bool IsNeedsDoNextMove() =>
            Time.time >= _nextUpdateTime;

        private void CalculateSegmentsPosition()
        {
            SnakeSegment[] segments = new SnakeSegment[_snakeModel.Segments.Count];
            segments[0] = CalculateHeadPosition();

            for (int i = 1; i < _snakeModel.Segments.Count; i++)
            {
                SnakeSegment snakeSegment = _snakeModel.Segments[i];
                snakeSegment.Position = _snakeModel.Segments[i - 1].Position;
                segments[i] = snakeSegment;
            }

            _snakeModel.UpdateSegments(segments.ToList());
        }

        private SnakeSegment CalculateHeadPosition()
        {
            SnakeSegment headSegment = _snakeModel.Segments[0];
            headSegment.Position = new Position(
                headSegment.Position.X + _snakeModel.MoveDirection.X,
                headSegment.Position.Y + _snakeModel.MoveDirection.Y);
            return headSegment;
        }

        private void CheckBordersCollision(Collider2D other)
        {
            if (_snakeModel.IsCanMoveThroughBorder &&
                other.gameObject.CompareTag(Tags.BorderTag) &&
                other.transform.parent.TryGetComponent(out BorderProvider borderProvider))
            {
                Traverse(borderProvider);
            }
        }

        private void Traverse(BorderProvider borderProvider)
        {
            List<SnakeSegment> segments = _snakeModel.Segments;
            SnakeSegment head = segments[0];
            Vector2Int oppositePosition = borderProvider.GetOppositeBorder(head.Position.ToVector2());
            head.Position = new Position(
                oppositePosition.x + _snakeModel.MoveDirection.X,
                oppositePosition.y + _snakeModel.MoveDirection.Y);
            segments[0] = head;
            _snakeModel.UpdateSegments(segments);
        }
    }
}