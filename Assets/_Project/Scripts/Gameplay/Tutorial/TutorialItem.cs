using System;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public abstract class TutorialItem : MonoBehaviour
    {
        [SerializeField] private TutorialCircle _circle;
        [SerializeField] private TutorialItemConfig _config;

        public event Action<TutorialItem> Deactivated;

        private bool IsActivated { get; set; }

        protected TutorialCircle Circle => _circle;

        protected TutorialItemConfig Config => _config;

        public void Initilize() =>
            OnInitialized();

        public void Activate()
        {
            if (IsActivated)
                return;

            IsActivated = true;
            OnActivated();
        }

        public void Deactivate()
        {
            if (IsActivated == false)
                return;

            IsActivated = false;
            OnDeactivated();

            Deactivated?.Invoke(this);
        }

        protected abstract void OnDeactivated();

        protected abstract void OnActivated();

        protected virtual void OnInitialized() { }

        public void Hide() =>
            gameObject.SetActive(false);

        public void Show() =>
            gameObject.SetActive(true);
    }
}