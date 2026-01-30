using SnakeGame.Infrastructure.Services;
using SnakeGame.Infrastructure.States;
using SnakeGame.Logic;

namespace SnakeGame.Infrastructure
{
    public class Game
    {
        public readonly GameStateMachine GameStateMachine;

        public Game(ICoroutineRunner coroutineRunner, LoadingCurtain loadingCurtain) =>
            GameStateMachine =
                new GameStateMachine(new SceneLoader(coroutineRunner), loadingCurtain, AllServices.Container, coroutineRunner);
    }
}