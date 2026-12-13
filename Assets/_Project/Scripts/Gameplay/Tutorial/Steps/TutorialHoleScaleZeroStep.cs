using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialHoleScaleZeroStep : TutorialStep
    {
        [SerializeField] private TutorialHole _hole;
        [SerializeField] private bool _restorePreviousScale;

        private float _previousScale;
        private float _previousSoftness;

        private void LateUpdate()
        {
            if (IsActive == false)
                return;

            if (_hole == null)
                return;

            _hole.SetScale(0);
            _hole.SetEdgeSoftness(0);

            Complete();
        }

        protected override void OnActivated()
        {
            if (_hole == null)
            {
                Debug.LogError($"{nameof(TutorialHoleSoftnessAnimationStep)}: _hole is not assigned", this);

                Complete();

                return;
            }

            _previousScale = _hole.Scale;
            _previousSoftness = _hole.EdgeSoftness;
        }

        protected override void OnDeactivated()
        {
            if (_restorePreviousScale && _hole != null)
            {
                _hole.SetScale(_previousScale);
                _hole.SetEdgeSoftness(_previousSoftness);
            }
        }
    }
}