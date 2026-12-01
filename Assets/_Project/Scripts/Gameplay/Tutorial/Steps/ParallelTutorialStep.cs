using System;
using System.Collections.Generic;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class ParallelTutorialStep : TutorialStep
    {
        private const string StepsMissingMessage = "Parallel tutorial steps list is missing.";
        private const string StepMissingMessage = "Parallel tutorial contains a missing step.";
        private const string DuplicateStepMessage = "Parallel tutorial contains a duplicate step.";
        private const string ActiveStepMessage = "Parallel tutorial cannot activate an already active step.";

        private readonly HashSet<TutorialStep> _completedSteps = new();

        [SerializeField] private TutorialStep[] _steps;

        private bool _isActivatingSteps;

        protected override void OnActivated()
        {
            ValidateSteps();
            _completedSteps.Clear();

            foreach (TutorialStep step in _steps)
                step.Completed += OnStepCompleted;

            _isActivatingSteps = true;

            try
            {
                foreach (TutorialStep step in _steps)
                    step.Activate();
            }
            finally
            {
                _isActivatingSteps = false;
            }

            TryComplete();
        }

        protected override void OnDeactivated()
        {
            _isActivatingSteps = false;

            foreach (TutorialStep step in _steps)
            {
                if (step == null)
                    continue;

                step.Completed -= OnStepCompleted;
                step.Deactivate();
            }

            _completedSteps.Clear();
        }

        private void OnStepCompleted(TutorialStep step)
        {
            _completedSteps.Add(step);

            if (_isActivatingSteps)
                return;

            TryComplete();
        }

        private void TryComplete()
        {
            if (_completedSteps.Count == _steps.Length)
                Complete();
        }

        private void ValidateSteps()
        {
            if (_steps == null)
                throw new InvalidOperationException(StepsMissingMessage);

            HashSet<TutorialStep> uniqueSteps = new();

            foreach (TutorialStep step in _steps)
            {
                if (step == null)
                    throw new InvalidOperationException(StepMissingMessage);

                if (step == this)
                    throw new InvalidOperationException(DuplicateStepMessage);

                if (uniqueSteps.Add(step) == false)
                    throw new InvalidOperationException(DuplicateStepMessage);

                if (step.IsActive)
                    throw new InvalidOperationException(ActiveStepMessage);
            }
        }
    }
}