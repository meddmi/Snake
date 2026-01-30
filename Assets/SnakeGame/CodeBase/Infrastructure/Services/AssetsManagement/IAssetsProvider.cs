using UnityEngine;

namespace SnakeGame.Infrastructure.Services.AssetsManagement
{
    public interface IAssetsProvider : IService
    {
        GameObject Instantiate(string path);
        T Instantiate<T>(string path);
        GameObject Instantiate(string path, Vector3 at);
        T Instantiate<T>(string path, Vector3 at);
        GameObject Instantiate(string path, Vector3 at, Transform parent);
        T Instantiate<T>(string path, Vector3 at, Transform parent);
    }
}