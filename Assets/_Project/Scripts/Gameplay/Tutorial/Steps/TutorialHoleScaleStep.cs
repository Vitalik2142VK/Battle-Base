using System;
using BattleBase.Gameplay.CameraNavigation;
using UnityEngine;
using VContainer;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialHoleScaleStep : TutorialStep
    {
        [SerializeField] private TutorialHole _hole;

        [Tooltip("Scale при максимальном отдалении камеры (CameraZoom.Value01 == 0)")]
        [SerializeField] private float _scaleAtFar = 1f;

        [Tooltip("Scale при максимальном приближении камеры (CameraZoom.Value01 == 1)")]
        [SerializeField] private float _scaleAtClose = 1f;

        [SerializeField] private bool _restorePreviousScale;

        private ICameraZoom _cameraZoom;

        private float _previousScale;
        private float _lastAppliedScale;
        private bool _hasAppliedScale;
        private bool _isActive;

        [Inject]
        public void Construct(ICameraZoom cameraZoom) =>
            _cameraZoom = cameraZoom ?? throw new ArgumentNullException(nameof(cameraZoom));

        protected override void OnActivated()
        {
            if (_hole == null)
            {
                Debug.LogError($"{nameof(TutorialHoleScaleStep)}: _hole is not assigned", this);
                Complete();

                return;
            }

            if (_cameraZoom == null)
            {
                Debug.LogError($"{nameof(TutorialHoleScaleStep)}: ICameraZoom is null — " +
                               $"скорее всего шаг не зарегистрирован в GameScopeFix", this);
                Complete();

                return;
            }

            _previousScale = _hole.Scale;
            _hasAppliedScale = false;
            _isActive = true;

            ApplyScale();
            Complete();
        }

        protected override void OnDeactivated()
        {
            _isActive = false;
            _hasAppliedScale = false;

            if (_restorePreviousScale && _hole != null)
                _hole.SetScale(_previousScale);
        }

        private void LateUpdate()
        {
            if (_isActive == false)
                return;

            if (_hole == null || _cameraZoom == null)
                return;

            ApplyScale();
        }

        private void ApplyScale()
        {
            float t = Mathf.Clamp01(_cameraZoom.Value01);
            float scale = Mathf.Lerp(_scaleAtFar, _scaleAtClose, t);

            if (_hasAppliedScale && Mathf.Approximately(scale, _lastAppliedScale))
                return;

            _lastAppliedScale = scale;
            _hasAppliedScale = true;

            _hole.SetScale(scale);
        }
    }
}