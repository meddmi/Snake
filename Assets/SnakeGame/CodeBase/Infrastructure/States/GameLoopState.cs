using SnakeGame.Logic;

namespace SnakeGame.Infrastructure.States
{
    public class GameLoopState : IState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly GameOverHandler _gameOverHandler;
        public GameLoopState(GameStateMachine gameStateMachine, GameOverHandler gameOverHandler)
        {
            _gameStateMachine = gameStateMachine;
            _gameOverHandler = gameOverHandler;
        }

        public void Exit()
        {
            _gameOverHandler.OnPresentationFinished -= HandleGameOver;
        }

        public void Enter()
        {
            _gameOverHandler.OnPresentationFinished += HandleGameOver;
        }

        private void HandleGameOver()
        {
            _gameStateMachine.Enter<InitModelState>();   
        }
    }
}