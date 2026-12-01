using System;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialHoleVisibilityStep : TutorialStep
    {
        private const string HoleMissingMessage = "Tutorial hole is missing.";

        [SerializeField] private TutorialHole _hole;
        [SerializeField] private TutorialHoleVisibilityMode _activationMode;
        [SerializeField] private TutorialHoleDeactivationMode _deactivationMode;

        private bool _previousVisibility;

        protected override void OnActivated()
        {
            if (_hole == null)
                throw new MissingReferenceException(HoleMissingMessage);

            _previousVisibility = _hole.IsShown;

            ApplyActivationMode();
            Complete();
        }

        protected override void OnDeactivated()
        {
            switch (_deactivationMode)
            {
                case TutorialHoleDeactivationMode.RestorePrevious:
                    SetVisibility(_previousVisibility);
                    break;

                case TutorialHoleDeactivationMode.Show:
                    _hole.Show();
                    break;

                case TutorialHoleDeactivationMode.Hide:
                    _hole.Hide();
                    break;

                case TutorialHoleDeactivationMode.KeepCurrent:
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_deactivationMode));
            }
        }

        private void ApplyActivationMode()
        {
            switch (_activationMode)
            {
                case TutorialHoleVisibilityMode.Show:
                    _hole.Show();
                    break;

                case TutorialHoleVisibilityMode.Hide:
                    _hole.Hide();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_activationMode));
            }
        }

        private void SetVisibility(bool isVisible)
        {
            if (isVisible)
                _hole.Show();
            else
                _hole.Hide();
        }
    }
}