using System.Collections;
using SnakeGame.Infrastructure;
using SnakeGame.Infrastructure.Services.PersistentProgress;
using SnakeGame.StaticData.Boosters;
using UnityEngine;

namespace SnakeGame.Logic.Boosters
{
    public class ModifySpeedBooster : IBoosterApplier
    {
        private readonly ModifySpeed _config;
        private readonly ICoroutineRunner _coroutineRunner;
        private readonly IPersistentProgressService _progressService;
        private Coroutine _revertRoutine;

        public ModifySpeedBooster(BoosterConfig config, IPersistentProgressService progressService, ICoroutineRunner coroutineRunner)
        {
            _coroutineRunner = coroutineRunner;
            _config = (ModifySpeed)config;
            _progressService = progressService;
        }


        public void Apply()
        {
            _progressService.Progress.SnakeModel.Speed += _config.Value;
            _revertRoutine = _coroutineRunner.StartCoroutine(Revert());
        }

        private IEnumerator Revert()
        {
            yield return new WaitForSeconds(_config.Duration);
            _progressService.Progress.SnakeModel.Speed -= _config.Value;
        }

        public void Dispose()
        {
            if(_revertRoutine != null)
                _coroutineRunner.StopCoroutine(_revertRoutine);
        }
    }
}
