using System.Collections.Generic;
using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.StaticData.Boosters;
using UnityEngine;

namespace SnakeGame.Logic.Boosters
{
    public class ChangeSegmentsBooster : IBoosterApplier
    {
        private readonly ChangeSegmentsCapacity _config;
        private readonly IPersistentProgressService _progressService;
        private readonly GameOverHandler _gameOverHandler;

        public ChangeSegmentsBooster(BoosterConfig config, IPersistentProgressService progressService, GameOverHandler gameOverHandler)
        {
            _config = (ChangeSegmentsCapacity)config;
            _progressService = progressService;
            _gameOverHandler = gameOverHandler;
        }

        public void Apply()
        {
            if (_config.Value > 0)
                AddSegments();
            if (_config.Value < 0)
                RemoveSegments();
        }

        private void RemoveSegments()
        {
            List<SnakeSegment> segments = new();
            int newAmount = _progressService.Progress.SnakeModel.Segments.Count - Mathf.Abs(_config.Value);
            if (newAmount > 1)
            {
                for (int i = 0; i < newAmount; i++)
                    segments.Add(_progressService.Progress.SnakeModel.Segments[i]);
                _progressService.Progress.SnakeModel.UpdateSegments(segments);
            }else
                _gameOverHandler.ShowResult();
        }

        private void AddSegments()
        {
            List<SnakeSegment> segments = _progressService.Progress.SnakeModel.Segments;
            segments.Add(new SnakeSegment(segments[^1].Position));
            _progressService.Progress.SnakeModel.UpdateSegments(segments);
        }

        public void Dispose() { }
    }
}