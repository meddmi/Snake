using System.Collections.Generic;
using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.StaticData.Boosters;
using UnityEngine;

namespace SnakeGame.Logic.Boosters
{
    public class ReverseDirectionBooster : IBoosterApplier
    {
        private readonly IPersistentProgressService _progressService;

        public ReverseDirectionBooster(BoosterConfig config, IPersistentProgressService progressService)
        {
            _progressService = progressService;
        }

        public void Apply()
        {
            List<SnakeSegment> segments = _progressService.Progress.SnakeModel.Segments;
            int middle = (int)Mathf.Floor(segments.Count / 2f);
            for (int i = 0; i < middle; i++)
                (segments[i], segments[^(i + 1)]) = (segments[^(i + 1)], segments[i]);
            _progressService.Progress.SnakeModel.UpdateSegments(segments);
            Position direction = _progressService.Progress.SnakeModel.MoveDirection;
            _progressService.Progress.SnakeModel.MoveDirection = new Position(direction.X * -1, direction.Y * -1);
        }

        public void Dispose() { }
    }
}