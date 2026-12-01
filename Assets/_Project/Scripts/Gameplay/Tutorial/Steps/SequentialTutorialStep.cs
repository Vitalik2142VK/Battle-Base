using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class SequentialTutorialStep : TutorialStep
    {
        [SerializeField] private TutorialStep[] _steps;

        private SequentialStepRunner _runner;

        protected override void OnActivated()
        {
            _runner = new SequentialStepRunner(this, _steps);
            _runner.Completed += OnRunnerCompleted;
            _runner.Start();
        }

        protected override void OnDeactivated()
        {
            if (_runner == null)
                return;

            _runner.Completed -= OnRunnerCompleted;
            _runner.Stop();
            _runner = null;
        }

        private void OnRunnerCompleted() =>
            Complete();
    }
}