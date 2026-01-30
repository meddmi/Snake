using System.Collections;
using SnakeGame.Infrastructure.Services;
using UnityEngine;

namespace SnakeGame.Infrastructure
{
    public interface ICoroutineRunner : IService
    {
        Coroutine StartCoroutine(IEnumerator coroutine);
        void StopCoroutine(Coroutine revertRoutine);
    }
}