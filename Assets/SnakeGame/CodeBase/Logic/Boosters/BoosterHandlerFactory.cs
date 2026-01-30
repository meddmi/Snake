using System;
using SnakeGame.Infrastructure;
using SnakeGame.Infrastructure.Services;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.StaticData.Boosters;

namespace SnakeGame.Logic.Boosters
{
    public class BoosterHandlerFactory : IService
    {
        private readonly IPersistentProgressService _persistentProgressService;
        private readonly ICoroutineRunner _coroutineRunner;
        private readonly GameOverHandler _gameOverHandler;

        public BoosterHandlerFactory(AllServices services)
        {
            _persistentProgressService = services.Single<IPersistentProgressService>();
            _coroutineRunner = services.Single<ICoroutineRunner>();
            _gameOverHandler = services.Single<GameOverHandler>();
        }

        public IBoosterApplier GetBoosterApplier(BoosterConfig config)
        {
            switch (config.Type)
            {
                case BoosterType.ChangeSegmentsCapacity:
                    return new ChangeSegmentsBooster(config, _persistentProgressService, _gameOverHandler);
                case BoosterType.ModifySpeed:
                    return new ModifySpeedBooster(config, _persistentProgressService, _coroutineRunner);
                case BoosterType.ReverseDirection:
                    return new ReverseDirectionBooster(config, _persistentProgressService);
                default:
                    throw new ArgumentException($"Invalid booster type {config.Type}");
            }
        }
    }
}
