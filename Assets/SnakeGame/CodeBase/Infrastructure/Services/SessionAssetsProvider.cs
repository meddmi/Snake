using System.Collections.Generic;
using UnityEngine;

namespace SnakeGame.Infrastructure.Services
{
    public class SessionAssetsProvider : IService
    {
        private List<GameObject> _activeAssets = new();

        public SessionAssetsProvider() { }

        public void AddActiveAsset(GameObject instance)
        {
            _activeAssets.Add(instance);
        }

        public void ClearSession()
        {
            foreach (GameObject instance in _activeAssets)
                Object.Destroy(instance);
            _activeAssets.Clear();
        }
    }
}