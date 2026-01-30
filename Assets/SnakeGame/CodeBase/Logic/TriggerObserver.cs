using System;
using SnakeGame.Utils;
using UnityEngine;

namespace SnakeGame.Logic
{
    [RequireComponent(typeof(Collider2D))]
    public class TriggerObserver : MonoBehaviour
    {
        public event Action<Collider2D> OnTriggerEnter;
        public event Action<Collider2D> OnTriggerExit;

        private void OnTriggerEnter2D(Collider2D other) =>
            OnTriggerEnter.TryToCall(other);
        private void OnTriggerExit2D(Collider2D other) =>
            OnTriggerExit.TryToCall(other);
    }
}
