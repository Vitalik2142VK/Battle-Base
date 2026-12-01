using System.Collections.Generic;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class Tutorial : MonoBehaviour
    {
        [SerializeField] private TutorialHole _hole;
        [SerializeField] private List<TutorialStep> _steps;

        private SequentialStepRunner _runner;
        private bool _isCompleted;

        private void Awake()
        {
            _hole.Initialize();

            _runner = new(null, _steps);
            _runner.StepCompleted += OnStepCompleted;
            _runner.Completed += OnAllStepsCompleted;
            _runner.Start();
        }

        private void OnDestroy()
        {
            if (_runner == null)
                return;

            _runner.Completed -= OnAllStepsCompleted;
            _runner.StepCompleted -= OnStepCompleted;
            _runner.Stop();
            _runner = null;
        }

        public void Show() =>
            gameObject.SetActive(true);

        public void Hide() =>
            gameObject.SetActive(false);

        public void Complete()
        {
            if (_isCompleted)
                return;

            _isCompleted = true;

            if (_runner != null)
            {
                _runner.Completed -= OnAllStepsCompleted;
                _runner.StepCompleted -= OnStepCompleted;
                _runner.Stop();
                _runner = null;
            }

            DestroyRemainingSteps();
            Destroy(gameObject);
        }

        private void OnStepCompleted(TutorialStep step)
        {
            if (step != null)
                Destroy(step.gameObject);
        }

        private void OnAllStepsCompleted() =>
            Complete();

        private void DestroyRemainingSteps()
        {
            if (_steps == null)
                return;

            for (int i = 0; i < _steps.Count; i++)
            {
                TutorialStep step = _steps[i];

                if (step != null)
                    Destroy(step.gameObject);
            }
        }
    }
}