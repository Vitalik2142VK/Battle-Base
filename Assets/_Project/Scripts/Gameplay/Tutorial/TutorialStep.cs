using System;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public abstract class TutorialStep : MonoBehaviour
    {
        public event Action<TutorialStep> Completed;

        public bool IsActive { get; private set; }

        public bool IsCompleted { get; private set; }

        public void Activate()
        {
            if (IsActive)
                return;

            IsActive = true;
            IsCompleted = false;
            gameObject.SetActive(true);

            try
            {
                OnActivated();
            }
            catch
            {
                if (IsActive)
                    Deactivate();

                throw;
            }
        }

        public void Complete()
        {
            if (IsActive == false || IsCompleted)
                return;

            IsCompleted = true;
            gameObject.AddComponent<TutorialStepCompletedMarker>();
            Completed?.Invoke(this);
        }

        public void Deactivate()
        {
            if (IsActive == false)
                return;

            IsActive = false;
            IsCompleted = false;

            try
            {
                OnDeactivated();
            }
            finally
            {
                gameObject.SetActive(false);
            }
        }

        protected abstract void OnDeactivated();

        protected abstract void OnActivated();
    }
}
