using System.Collections.Generic;
using SnakeGame.Data;
using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.Infrastructure.Services.StaticData;
using SnakeGame.Utils;
using UnityEngine;

namespace SnakeGame.Infrastructure.States
{
    public class InitModelState : IState
    {
        private const string GameSceneName = "Game";

        private readonly GameStateMachine _gameStateMachine;
        private readonly IPersistentProgressService _progressService;
        private readonly IStaticDataService _staticDataService;

        public InitModelState(GameStateMachine gameStateMachine, IPersistentProgressService progressService,
            IStaticDataService staticDataService)
        {
            _gameStateMachine = gameStateMachine;
            _progressService = progressService;
            _staticDataService = staticDataService;
        }

        public void Enter()
        {
            _progressService.Progress = NewProgress();
            _gameStateMachine.Enter<LoadLevelState, string>(GameSceneName);
        }

        public void Exit() { }

        private GameModel NewProgress()
        {
            List<SnakeSegment> segments = new();
            for (int i = 0; i < _staticDataService.SnakeConfig.InitialSize; i++)
            {
                segments.Add(new SnakeSegment
                {
                    Position = new Position(-i, 0)
                });
            }

            return new GameModel
            {
                SnakeModel = new SnakeModel
                {
                    Segments = segments,
                    MoveDirection = Vector2Int.right.ToPosition(),
                    Speed = _staticDataService.SnakeConfig.BaseSpeed,
                    IsCanMoveThroughBorder = _staticDataService.SnakeConfig.IsCanMoveThroughBorder
                },
                BoostersData = new BoostersData()
            };
        }
    }
}