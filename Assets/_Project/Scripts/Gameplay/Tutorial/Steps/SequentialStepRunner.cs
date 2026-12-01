using System;
using System.Collections.Generic;

namespace BattleBase.Gameplay.TutorialSpace
{
    public sealed class SequentialStepRunner
    {
        private const string StepMissingMessage = "Sequential step runner: contains a missing step.";
        private const string SelfReferenceMessage = "Sequential step runner: contains itself.";
        private const string DuplicateStepMessage = "Sequential step runner: contains a duplicate step.";

        private readonly TutorialStep _owner;
        private readonly IReadOnlyList<TutorialStep> _steps;

        private int _currentIndex = -1;
        private TutorialStep _currentStep;
        private bool _isRunning;

        public SequentialStepRunner(TutorialStep owner, IReadOnlyList<TutorialStep> steps)
        {
            _owner = owner;
            _steps = steps ?? throw new ArgumentNullException(nameof(steps));
        }

        public TutorialStep CurrentStep => _currentStep;

        public bool IsRunning => _isRunning;

        public event Action<TutorialStep> StepActivated;
        public event Action<TutorialStep> StepCompleted;
        public event Action Completed;

        public void Start()
        {
            if (_isRunning)
                return;

            Validate();

            for (int i = 0; i < _steps.Count; i++)
            {
                TutorialStep step = _steps[i];

                if (step != null)
                    step.gameObject.SetActive(false);
            }

            _currentIndex = -1;
            _currentStep = null;
            _isRunning = true;
            ActivateNextStep();
        }

        public void Stop()
        {
            if (_isRunning == false)
                return;

            _isRunning = false;
            DeactivateCurrentStep();
        }

        private void ActivateNextStep()
        {
            DeactivateCurrentStep();

            if (_isRunning == false)
                return;

            _currentIndex++;

            if (_currentIndex >= _steps.Count)
            {
                _isRunning = false;
                Completed?.Invoke();

                return;
            }

            _currentStep = _steps[_currentIndex];
            _currentStep.Completed += OnStepCompletedInternal;
            StepActivated?.Invoke(_currentStep);
            _currentStep.Activate();
        }

        private void OnStepCompletedInternal(TutorialStep step)
        {
            if (step != _currentStep)
                return;

            _currentStep.Completed -= OnStepCompletedInternal;

            _currentStep.Deactivate();
            TutorialStep completed = _currentStep;
            _currentStep = null;

            StepCompleted?.Invoke(completed);

            ActivateNextStep();
        }

        private void DeactivateCurrentStep()
        {
            if (_currentStep == null)
                return;

            _currentStep.Completed -= OnStepCompletedInternal;
            _currentStep.Deactivate();
            _currentStep = null;
        }

        private void Validate()
        {
            HashSet<TutorialStep> unique = new();

            for (int i = 0; i < _steps.Count; i++)
            {
                TutorialStep step = _steps[i];

                if (step == null)
                    throw new InvalidOperationException(StepMissingMessage);

                if (step == _owner)
                    throw new InvalidOperationException(SelfReferenceMessage);

                if (unique.Add(step) == false)
                    throw new InvalidOperationException(DuplicateStepMessage);
            }
        }
    }
}