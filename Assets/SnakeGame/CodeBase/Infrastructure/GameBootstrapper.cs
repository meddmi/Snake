using SnakeGame.Infrastructure.States;
using SnakeGame.Logic;
using UnityEngine;

namespace SnakeGame.Infrastructure
{
    public class GameBootstrapper : MonoBehaviour, ICoroutineRunner
    {
        public LoadingCurtain curtainPrefab;
        private Game _game;

        private void Awake()
        {
            _game = new Game(this, Instantiate(curtainPrefab));
            _game.GameStateMachine.Enter<BootstrapState>();

            DontDestroyOnLoad(this);
        }
    }
}