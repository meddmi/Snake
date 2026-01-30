using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SnakeGame.Infrastructure.Services.AssetsManagement
{
    public class AssetsProvider : IAssetsProvider
    {
        public GameObject Instantiate(string path) =>
            Object.Instantiate(Resources.Load<GameObject>(path));

        public T Instantiate<T>(string path) =>
            GetComponent<T>(path, Instantiate(path));
        
        public GameObject Instantiate(string path, Vector3 at) =>
            Object.Instantiate(Resources.Load<GameObject>(path), at, Quaternion.identity);

        public T Instantiate<T>(string path, Vector3 at) =>
            GetComponent<T>(path, Instantiate(path, at));

        public GameObject Instantiate(string path, Vector3 at, Transform parent) =>
            Object.Instantiate(Resources.Load<GameObject>(path), at, Quaternion.identity, parent);

        public T Instantiate<T>(string path, Vector3 at, Transform parent) =>
            GetComponent<T>(path, Instantiate(path, at, parent));

        private static T GetComponent<T>(string path, GameObject instance)
        {
            if (instance.TryGetComponent(out T component))
                return component;

            throw new Exception($"Can't find component of type {typeof(T)} on object from {path}");
        }
    }
}