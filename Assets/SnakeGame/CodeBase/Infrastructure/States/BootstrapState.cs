using SnakeGame.Infrastructure.Factory;
using SnakeGame.Infrastructure.Services;
using SnakeGame.Infrastructure.Services.AssetsManagement;
using SnakeGame.Infrastructure.Services.Inputs;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.Infrastructure.Services.StaticData;
using SnakeGame.Logic;
using SnakeGame.Logic.Boosters;

namespace SnakeGame.Infrastructure.States
{
    public class BootstrapState : IState
    {
        private const string Initial = "Initial";
        private readonly GameStateMachine _stateMachine;
        private readonly SceneLoader _sceneLoader;
        private readonly AllServices _services;

        public BootstrapState(GameStateMachine stateMachine, SceneLoader sceneLoader, AllServices services,
            ICoroutineRunner coroutineRunner)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            _services = services;

            RegisterServices(coroutineRunner);
        }

        public void Enter() =>
            _sceneLoader.Load(Initial, onLoaded: EnterLoadLevel);

        public void Exit() { }

        private void EnterLoadLevel() =>
            _stateMachine.Enter<InitModelState>();

        private void RegisterServices(ICoroutineRunner coroutineRunner)
        {
            _services.RegisterSingle(coroutineRunner);
            RegisterStaticDataService();

            _services.RegisterSingle<IGameStateMachine>(_stateMachine);

            RegisterAssetProvider();

            _services.RegisterSingle<IInputService>(new StandaloneInputService());
            var persistentProgressService = new PersistentProgressService();
            _services.RegisterSingle<IPersistentProgressService>(persistentProgressService);

            var sessionAssetsProvider = new SessionAssetsProvider();
            _services.RegisterSingle(sessionAssetsProvider);
            _services.RegisterSingle(new GameOverHandler(sessionAssetsProvider));
            _services.RegisterSingle(new BoosterHandlerFactory(_services));
            var gameFactory = new GameFactory(_services);
            _services.RegisterSingle<IGameFactory>(gameFactory);
        }

        private void RegisterAssetProvider() =>
            _services.RegisterSingle<IAssetsProvider>(new AssetsProvider());

        private void RegisterStaticDataService()
        {
            IStaticDataService staticDataService = new StaticDataService();
            staticDataService.LoadData();
            _services.RegisterSingle(staticDataService);
        }
    }
}