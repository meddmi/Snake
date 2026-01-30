using System;
using System.Collections.Generic;
using SnakeGame.Data.Snake;
using SnakeGame.Infrastructure.Services;
using SnakeGame.Infrastructure.Services.AssetsManagement;
using SnakeGame.Infrastructure.Services.Inputs;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.Infrastructure.Services.StaticData;
using SnakeGame.Logic;
using SnakeGame.Logic.Boosters;
using SnakeGame.Logic.HUD;
using SnakeGame.Logic.Snake;
using SnakeGame.StaticData;
using SnakeGame.StaticData.Boosters;
using SnakeGame.Utils;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SnakeGame.Infrastructure.Factory
{
    public class GameFactory : IGameFactory
    {
        private readonly IStaticDataService _staticDataService;
        private readonly IInputService _inputService;
        private readonly BoosterHandlerFactory _boosterHandlerFactory;
        private readonly IPersistentProgressService _persistentProgressService;
        private readonly GameOverHandler _gameOverHandler;
        private readonly IAssetsProvider _assetsProvider;
        private readonly SessionAssetsProvider _sessionAssetsProvider;

        public GameFactory(AllServices services)
        {
            _boosterHandlerFactory = services.Single<BoosterHandlerFactory>();
            _staticDataService = services.Single<IStaticDataService>();
            _inputService = services.Single<IInputService>();
            _persistentProgressService = services.Single<IPersistentProgressService>();
            _gameOverHandler = services.Single<GameOverHandler>();
            _assetsProvider = services.Single<IAssetsProvider>();
            _sessionAssetsProvider = services.Single<SessionAssetsProvider>();
        }

        public GameObject CreateSnake(SnakeModel snakeModel)
        {
            GameObject snake = Object.Instantiate(_staticDataService.SnakeConfig.BasePrefab);
            var snakeRenderer = snake.GetComponent<SnakeRenderer>();
            snakeRenderer.Construct(snakeModel, this);
            var snakeTriggerObserver = snakeRenderer.Head.GetComponent<TriggerObserver>();
            snake.GetComponent<BoosterActivator>()
                .Construct(_boosterHandlerFactory, snakeTriggerObserver, _persistentProgressService);
            snake.GetComponent<GameOverWatcher>().Construct(snakeModel, snakeTriggerObserver, _gameOverHandler);
            snake.GetComponent<SnakeMovement>().Construct(_inputService, snakeModel, snakeTriggerObserver);
            _sessionAssetsProvider.AddActiveAsset(snake);
            return snake;
        }

        public GameObject CreateSnakeSegment(SnakeSegmentType type, Vector2 position, Transform parent, bool isHead)
        {
            if (_staticDataService.SnakeSegments.TryGetValue(type, out SnakeSegmentConfig snakeSegment))
            {
                GameObject segment = Object.Instantiate(snakeSegment.Prefab, position, Quaternion.identity, parent);
                if (!isHead)
                    segment.transform.localScale = Vector3.one * .9f;
                return segment;
            }

            throw new Exception($"SnakeSegmentFactory: Can't create segment of type {type}");
        }

        public Booster CreateBooster(Vector2 at)
        {
            BoosterConfig boosterConfig = _staticDataService.Boosters.GetRandom();
            GameObject instance = Object.Instantiate(boosterConfig.Prefab, at, Quaternion.identity);
            var booster = instance.GetComponent<Booster>();
            booster.Construct(boosterConfig);
            return booster;
        }
        
        public HUD CreateHUD()
        {
            HUD hud = _assetsProvider.Instantiate<HUD>(AssetsPath.HUD);
            hud.Construct(_persistentProgressService);
            _sessionAssetsProvider.AddActiveAsset(hud.gameObject);
            return hud;
        }
        
        public BoosterSpawner CreateBoosterSpawner()
        {
            BoosterSpawner spawner = _assetsProvider.Instantiate<BoosterSpawner>(AssetsPath.BoosterSpawner);
            spawner.Construct(this, _persistentProgressService.Progress.SnakeModel);
            _sessionAssetsProvider.AddActiveAsset(spawner.gameObject);
            return spawner;
        }

        public void ClearAssets()
        {
            
        }
    }
}