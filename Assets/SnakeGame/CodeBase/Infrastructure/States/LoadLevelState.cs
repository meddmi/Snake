using SnakeGame.Infrastructure.Factory;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.Logic;
using SnakeGame.Logic.Boosters;
using SnakeGame.Logic.HUD;
using Object = UnityEngine.Object;

namespace SnakeGame.Infrastructure.States
{
    public class LoadLevelState : IPayloadedState<string>
    {
        private readonly GameStateMachine _stateMachine;
        private readonly SceneLoader _sceneLoader;
        private readonly LoadingCurtain _loadingCurtain;
        private readonly IGameFactory _gameFactory;
        private readonly IPersistentProgressService _persistentProgressService;

        public LoadLevelState(GameStateMachine stateMachine, SceneLoader sceneLoader, LoadingCurtain loadingCurtain,
            IGameFactory gameFactory, IPersistentProgressService persistentProgressService)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
            _loadingCurtain = loadingCurtain;
            _gameFactory = gameFactory;
            _persistentProgressService = persistentProgressService;
        }

        public void Enter(string sceneName)
        {
            _loadingCurtain.Show();
            _sceneLoader.Load(sceneName, onLoaded: OnLoaded);
        }

        public void Exit() =>
            _loadingCurtain.Hide();

        private void OnLoaded()
        {
            _gameFactory.CreateSnake(_persistentProgressService.Progress.SnakeModel);
            _gameFactory.CreateBoosterSpawner();
            _gameFactory.CreateHUD();
            _stateMachine.Enter<GameLoopState>();
        }
    }
}