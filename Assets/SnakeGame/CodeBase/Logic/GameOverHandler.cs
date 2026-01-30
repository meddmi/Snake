using System;
using SnakeGame.Infrastructure.Services;
using SnakeGame.Utils;

namespace SnakeGame.Logic
{
    public class GameOverHandler : IService
    {
        private readonly SessionAssetsProvider _sessionAssetsProvider;
        public event Action OnPresentationFinished;

        public GameOverHandler(SessionAssetsProvider sessionAssetsProvider)
        {
            _sessionAssetsProvider = sessionAssetsProvider;
        }

        public void ShowResult()
        {
            _sessionAssetsProvider.ClearSession();
            OnPresentationFinished.TryToCall();
        }
    }
}