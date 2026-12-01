using System;
using BattleBase.Gameplay.CameraNavigation;
using DG.Tweening;
using UnityEngine;
using VContainer;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialCameraZoomStep : TutorialStep
    {
        [Tooltip("0 — максимально близко, 1 — максимально далеко")]
        [SerializeField][Range(0f, 1f)] private float _targetValue01 = 0f;

        [Tooltip("0 — установить мгновенно")]
        [SerializeField][Min(0f)] private float _transitionDuration = 1f;

        [SerializeField] private Ease _easy = Ease.OutQuad;

        private ICameraZoom _cameraZoom;
        private ICameraDragger _dragger;

        private Tween _tween;

        public float CameraZoomValue01 => 1f - Mathf.Clamp01(_targetValue01);

        private void OnDestroy()
        {
            _tween?.Kill();
            _tween = null;
        }

        [Inject]
        public void Construct(ICameraZoom cameraZoom, ICameraDragger dragger)
        {
            _cameraZoom = cameraZoom ?? throw new ArgumentNullException(nameof(cameraZoom));
            _dragger = dragger ?? throw new ArgumentNullException(nameof(dragger));
        }

        protected override void OnActivated()
        {
            _tween?.Kill();
            _dragger.Disable();
            float targetZoomValue = 1f - Mathf.Clamp01(_targetValue01);

            if (_transitionDuration <= 0f || Mathf.Approximately(_cameraZoom.Value01, targetZoomValue))
            {
                _cameraZoom.SetValue01(targetZoomValue);
                _dragger.Enable();
                Complete();

                return;
            }

            _tween = DOTween
                .To(
                    () => _cameraZoom.Value01,
                    v => _cameraZoom.SetValue01(v),
                    targetZoomValue,
                    _transitionDuration)
                .SetEase(_easy)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    if (this == null)
                        return;

                    _dragger.Enable();
                    Complete();
                })
                .OnKill(() =>
                {
                    if (this == null)
                        return;

                    _dragger?.Enable();
                });
        }

        protected override void OnDeactivated()
        {
            _tween?.Kill();
            _tween = null;
            _dragger.Enable();
        }
    }
}