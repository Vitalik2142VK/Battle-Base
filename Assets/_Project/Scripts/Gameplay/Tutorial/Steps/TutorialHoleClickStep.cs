using System;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialHoleClickStep : TutorialStep
    {
        private const string HoleMissingMessage = "Tutorial hole is missing.";

        [SerializeField] private TutorialHole _hole;
        [SerializeField] private TutorialHoleClickEvent _clickEvent;

        protected override void OnActivated()
        {
            if (_hole == null)
                throw new MissingReferenceException(HoleMissingMessage);

            SubscribeToClickEvent();
        }

        protected override void OnDeactivated()
        {
            if (_hole == null)
                return;

            UnsubscribeFromClickEvent();
        }

        private void SubscribeToClickEvent()
        {
            switch (_clickEvent)
            {
                case TutorialHoleClickEvent.Any:
                    _hole.AnyClicked += OnHoleClicked;
                    break;

                case TutorialHoleClickEvent.Hole:
                    _hole.HoleClicked += OnHoleClicked;
                    break;

                case TutorialHoleClickEvent.Panel:
                    _hole.PanelClicked += OnHoleClicked;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_clickEvent));
            }
        }

        private void UnsubscribeFromClickEvent()
        {
            switch (_clickEvent)
            {
                case TutorialHoleClickEvent.Any:
                    _hole.AnyClicked -= OnHoleClicked;
                    break;

                case TutorialHoleClickEvent.Hole:
                    _hole.HoleClicked -= OnHoleClicked;
                    break;

                case TutorialHoleClickEvent.Panel:
                    _hole.PanelClicked -= OnHoleClicked;
                    break;
            }
        }

        private void OnHoleClicked() =>
            Complete();
    }
}