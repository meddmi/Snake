using System.Collections.Generic;
using SnakeGame.Data;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.Logic.Boosters;
using UnityEngine;

namespace SnakeGame.Logic.Snake
{
    public class BoosterActivator : MonoBehaviour
    {
        private readonly List<IBoosterApplier> _handlers = new();
        private BoosterHandlerFactory _factory;
        private TriggerObserver _observer;
        private IPersistentProgressService _persistentProgressService;

        public void Construct(BoosterHandlerFactory factory, TriggerObserver observer, IPersistentProgressService persistentProgressService)
        {
            _factory = factory;
            _observer = observer;
            _persistentProgressService = persistentProgressService;

            _observer.OnTriggerEnter += HandleCollision;
        }

        private void OnDestroy()
        {
            if(_observer != null)
                _observer.OnTriggerEnter -= HandleCollision;

            foreach (IBoosterApplier handler in _handlers)
                handler.Dispose();
            
            _handlers.Clear();
        }

        private void HandleCollision(Collider2D other)
        {
            if (other.gameObject.CompareTag(Tags.BoosterTag) && 
                other.transform.parent.TryGetComponent(out Booster booster))
            {
                IBoosterApplier handler = _factory.GetBoosterApplier(booster.Config);
                booster.Destroy();
                handler.Apply();
                _handlers.Add(handler);
                _persistentProgressService.Progress.BoostersData.Collect();
            }
        }
    }
}
