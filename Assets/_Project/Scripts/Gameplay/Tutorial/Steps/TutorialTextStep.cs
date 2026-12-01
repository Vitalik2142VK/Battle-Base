using System;
using BattleBase.Localization;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialTextStep : TutorialStep
    {
        private const string TextMissingMessage = "Localized text is missing.";

        [SerializeField] private LocalizedText _text;
        [SerializeField] private LanguageTextsSet _textsSet;
        [SerializeField] private TutorialTextActivationMode _activationMode = TutorialTextActivationMode.SetText;
        [SerializeField] private TutorialTextDeactivationMode _deactivationMode;

        private ILanguageTextsSet _previousTexts;
        private bool _previousVisibility;

        protected override void OnActivated()
        {
            if (_text == null)
                throw new MissingReferenceException(TextMissingMessage);

            SavePreviousState();
            ApplyActivationMode();
            Complete();
        }

        protected override void OnDeactivated()
        {
            switch (_deactivationMode)
            {
                case TutorialTextDeactivationMode.RestorePrevious:
                    RestorePreviousState();
                    break;

                case TutorialTextDeactivationMode.ClearAndHide:
                    _text.ClearText();
                    _text.Hide();
                    break;

                case TutorialTextDeactivationMode.KeepCurrent:
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_deactivationMode));
            }
        }

        private void SavePreviousState()
        {
            _previousTexts = _text.Texts;
            _previousVisibility = _text.IsShown;
        }

        private void ApplyActivationMode()
        {
            switch (_activationMode)
            {
                case TutorialTextActivationMode.SetText:
                    _text.SetTexts(_textsSet);
                    _text.Show();
                    break;

                case TutorialTextActivationMode.ClearAndHide:
                    _text.ClearText();
                    _text.Hide();
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_activationMode));
            }
        }

        private void RestorePreviousState()
        {
            _text.SetTexts(_previousTexts);

            if (_previousVisibility)
                _text.Show();
            else
                _text.Hide();
        }
    }
}