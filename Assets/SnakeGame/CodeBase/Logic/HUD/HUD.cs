using SnakeGame.Infrastructure.Services.PersistentProgress;
using TMPro;
using UnityEngine;

namespace SnakeGame.Logic.HUD
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text score;
    
        private IPersistentProgressService _persistentProgressService;

        public void Construct(IPersistentProgressService persistentProgressService)
        {
            UpdateScore(0);
            _persistentProgressService = persistentProgressService;
            _persistentProgressService.Progress.BoostersData.OnCollected += HandleBoosterCollected;
        }

        private void OnDestroy()
        {
            if(_persistentProgressService != null)
                _persistentProgressService.Progress.BoostersData.OnCollected -= HandleBoosterCollected;
        }

        private void HandleBoosterCollected() =>
            UpdateScore(_persistentProgressService.Progress.BoostersData.Collected);

        private void UpdateScore(int value) =>
            score.text = $"Score: {value}";
    }
}
