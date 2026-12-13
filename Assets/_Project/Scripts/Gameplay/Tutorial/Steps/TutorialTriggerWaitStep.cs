using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialTriggerWaitStep : TutorialStep
    {
        [SerializeField] private TutorialTrigger _trigger;
        [SerializeField] private bool _isRemoveTrigger = true;

        protected override void OnActivated()
        {
            if (_trigger == null)
                throw new System.NullReferenceException(nameof(_trigger));

            if (_trigger.IsActive)
                OnActive();
            else
                _trigger.Activated += OnActive;
        }

        protected override void OnDeactivated()
        {
            if (_trigger != null)
                _trigger.Activated -= OnActive;
        }

        private void OnActive()
        {
            if (_isRemoveTrigger)
                Destroy(_trigger);

            Complete();
        }
    }
}