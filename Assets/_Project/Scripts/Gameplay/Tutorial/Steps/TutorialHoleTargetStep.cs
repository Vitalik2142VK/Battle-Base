using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialHoleTargetStep : TutorialStep
    {
        [SerializeField] private Transform _target;
        [SerializeField] private TutorialHole _hole;
        [SerializeField] private bool _restorePreviousPosition;
        [SerializeField] private bool _isFollow;

        private Vector2 _previousPosition;

        private void LateUpdate()
        {
            if (_isFollow == false)
                return;

            if (_target == null)
                return;

            if (_target is RectTransform rectTransform)
                _hole.SetPosition(rectTransform);
            else
                _hole.SetPosition(_target.position);
        }

        public void SetTarget(Transform target) =>
            _target = target != null ? target : throw new System.ArgumentNullException(nameof(target));

        protected override void OnActivated()
        {
            _previousPosition = _hole.Position;

            if (_target is RectTransform rectTransform)
                _hole.SetPosition(rectTransform);
            else
                _hole.SetPosition(_target.position);

            Complete();
        }

        protected override void OnDeactivated()
        {
            if (_restorePreviousPosition)
                _hole.SetLocalPosition(_previousPosition);
        }
    }
}