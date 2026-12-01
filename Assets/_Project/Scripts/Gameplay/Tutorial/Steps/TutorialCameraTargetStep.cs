using System;
using BattleBase.Gameplay.CameraNavigation;
using DG.Tweening;
using UnityEngine;
using VContainer;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialCameraTargetStep : TutorialStep
    {
        [SerializeField] private Transform _cameraTarget;
        [SerializeField] private float _transitionDuration = 1f;
        [SerializeField] private Ease _easy = Ease.OutQuad;

        [Tooltip("Опционально: если задан — финальная позиция учитывает будущий размер камеры")]
        [SerializeField] private TutorialCameraZoomStep _zoomStep;

        [Header("Hold after tween")]
        [SerializeField] private TargetHoldMode _holdMode = TargetHoldMode.CompleteImmediately;

        private ICameraHandle _cameraHandle;
        private ICameraDragger _dragger;
        private IInertiaSnapbackApplier _inertiaApplier;
        private ICameraSnapBack _snapBack;
        private IFrustumProjectionService _frustumProjectionService;
        private ICameraArea _cameraArea;
        private ICameraOrientationAdapter _orientationAdapter;

        private Tween _positionTween;
        private Tween _sizeTween;
        private int _remainingTweens;
        private bool _isHolding;
        private float _lastSize;

        private void OnDestroy() =>
            KillTweens();

        private void LateUpdate()
        {
            if (_isHolding == false)
                return;

            if (_cameraHandle == null || _cameraTarget == null)
                return;

            float currentSize = _cameraHandle.ProjectionSize;

            if (Mathf.Abs(currentSize - _lastSize) <= Mathf.Epsilon)
                return;

            RetargetToTarget();
        }

        [Inject]
        public void Construct(
            ICameraHandle cameraHandle,
            ICameraDragger dragger,
            IInertiaSnapbackApplier inertiaApplier,
            ICameraSnapBack snapBack,
            IFrustumProjectionService frustumProjectionService,
            ICameraArea cameraArea,
            ICameraOrientationAdapter orientationAdapter)
        {
            _cameraHandle = cameraHandle ?? throw new ArgumentNullException(nameof(cameraHandle));
            _dragger = dragger ?? throw new ArgumentNullException(nameof(dragger));
            _inertiaApplier = inertiaApplier ?? throw new ArgumentNullException(nameof(inertiaApplier));
            _snapBack = snapBack ?? throw new ArgumentNullException(nameof(snapBack));
            _frustumProjectionService = frustumProjectionService ?? throw new ArgumentNullException(nameof(frustumProjectionService));
            _cameraArea = cameraArea ?? throw new ArgumentNullException(nameof(cameraArea));
            _orientationAdapter = orientationAdapter ?? throw new ArgumentNullException(nameof(orientationAdapter));
        }

        protected override void OnActivated()
        {
            KillTweens();
            _isHolding = false;
            _frustumProjectionService.Refresh();
            _dragger.Disable();
            _inertiaApplier.ResetInertia();
            Vector3 startRig = _cameraHandle.CameraRigPosition;
            GroundProjection currentProjection = GetProjection();
            Vector3 currentCenter = currentProjection.Center;
            Vector3 desiredCenter = _cameraTarget.position;
            desiredCenter.y = currentCenter.y;
            bool hasZoom = _zoomStep != null;

            float targetSize = hasZoom
                ? ComputeTargetSize(_zoomStep.CameraZoomValue01)
                : _cameraHandle.ProjectionSize;

            bool sizeWillChange = hasZoom &&
                Mathf.Abs(_cameraHandle.ProjectionSize - targetSize) > Mathf.Epsilon;

            GroundProjection futureProjection = sizeWillChange
                ? ComputeProjectionForSize(targetSize)
                : currentProjection;

            Vector3 futureCenter = futureProjection.Center;
            Vector3 rigDelta = desiredCenter - futureCenter;
            rigDelta.y = 0f;
            Vector3 targetRig = startRig + rigDelta;

            targetRig = ClampRigToBounds(
                startRig,
                targetRig,
                futureProjection,
                _cameraArea.OvershootBounds);

            _remainingTweens = sizeWillChange ? 2 : 1;

            _positionTween = DOTween
                .To(
                    () => _cameraHandle.CameraRigPosition,
                    pos =>
                    {
                        if (_cameraHandle == null || _cameraHandle.CameraRigTransform == null)
                            return;

                        _cameraHandle.SetCameraRigPosition(pos);
                    },
                    targetRig,
                    _transitionDuration)
                .SetEase(_easy)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject)
                .OnComplete(OnTweenPartDone);

            if (sizeWillChange)
            {
                _sizeTween = DOTween
                    .To(
                        () => _cameraHandle.ProjectionSize,
                        size =>
                        {
                            if (_cameraHandle == null)
                                return;

                            _cameraHandle.SetProjectionSize(size);
                        },
                        targetSize,
                        _transitionDuration)
                    .SetEase(_easy)
                    .SetUpdate(true)
                    .SetTarget(this)
                    .SetLink(gameObject)
                    .OnComplete(OnTweenPartDone);
            }
        }

        protected override void OnDeactivated()
        {
            _isHolding = false;
            KillTweens();
            _dragger.Enable();
        }

        private void OnTweenPartDone()
        {
            if (--_remainingTweens > 0)
                return;

            if (this == null)
                return;

            _snapBack.ClampByOvershoot();

            if (_holdMode == TargetHoldMode.CompleteImmediately)
            {
                _dragger.Enable();
                Complete();

                return;
            }

            _lastSize = _cameraHandle.ProjectionSize;
            _isHolding = true;

            Complete();
        }

        private void RetargetToTarget()
        {
            _frustumProjectionService.Refresh();
            Vector3 startRig = _cameraHandle.CameraRigPosition;
            GroundProjection currentProjection = GetProjection();
            Vector3 currentCenter = currentProjection.Center;
            Vector3 desiredCenter = _cameraTarget.position;
            desiredCenter.y = currentCenter.y;

            float targetSize = _zoomStep != null
                ? ComputeTargetSize(_zoomStep.CameraZoomValue01)
                : _cameraHandle.ProjectionSize;

            bool sizeWillChange = _zoomStep != null &&
                Mathf.Abs(_cameraHandle.ProjectionSize - targetSize) > Mathf.Epsilon;

            GroundProjection futureProjection = sizeWillChange
                ? ComputeProjectionForSize(targetSize)
                : currentProjection;

            Vector3 futureCenter = futureProjection.Center;
            Vector3 rigDelta = desiredCenter - futureCenter;
            rigDelta.y = 0f;
            Vector3 targetRig = startRig + rigDelta;

            targetRig = ClampRigToBounds(
                startRig,
                targetRig,
                futureProjection,
                _cameraArea.OvershootBounds);

            if (sizeWillChange)
            {
                _cameraHandle.SetProjectionSize(targetSize);
                _frustumProjectionService.Refresh();
            }

            if (_cameraHandle == null || _cameraHandle.CameraRigTransform == null)
                return;

            _cameraHandle.SetCameraRigPosition(targetRig);
            _snapBack.ClampByOvershoot();
            _lastSize = _cameraHandle.ProjectionSize;
        }

        private void KillTweens()
        {
            _positionTween?.Kill();
            _sizeTween?.Kill();
            _positionTween = null;
            _sizeTween = null;
        }

        private float ComputeTargetSize(float cameraZoomValue01)
        {
            float max = _orientationAdapter.MaximumSize;
            float min = _orientationAdapter.MinimumSize;

            return max - Mathf.Clamp01(cameraZoomValue01) * (max - min);
        }

        private GroundProjection GetProjection() =>
            _frustumProjectionService.GetProjection(FrustumSizeType.MinimumWidthAndHeight, FrustumShape.Rectangle);

        private GroundProjection ComputeProjectionForSize(float size)
        {
            float savedSize = _cameraHandle.ProjectionSize;
            _cameraHandle.SetProjectionSize(size);
            _frustumProjectionService.Refresh();
            GroundProjection projection = GetProjection();
            _cameraHandle.SetProjectionSize(savedSize);
            _frustumProjectionService.Refresh();

            return projection;
        }

        private static Vector3 ClampRigToBounds(
            Vector3 currentRigPosition,
            Vector3 targetRigPosition,
            GroundProjection projection,
            Bounds bounds)
        {
            Vector3 delta = targetRigPosition - currentRigPosition;
            delta.y = 0f;

            float minX = Mathf.Min(
                projection.LeftUp.x, projection.LeftDown.x,
                projection.RightUp.x, projection.RightDown.x) + delta.x;

            float maxX = Mathf.Max(
                projection.LeftUp.x, projection.LeftDown.x,
                projection.RightUp.x, projection.RightDown.x) + delta.x;

            float minZ = Mathf.Min(
                projection.LeftUp.z, projection.LeftDown.z,
                projection.RightUp.z, projection.RightDown.z) + delta.z;

            float maxZ = Mathf.Max(
                projection.LeftUp.z, projection.LeftDown.z,
                projection.RightUp.z, projection.RightDown.z) + delta.z;

            float centerX = projection.Center.x + delta.x;
            float centerZ = projection.Center.z + delta.z;

            float correctionX = ComputeCorrection(
                minX, maxX, bounds.min.x, bounds.max.x, centerX, bounds.center.x);

            float correctionZ = ComputeCorrection(
                minZ, maxZ, bounds.min.z, bounds.max.z, centerZ, bounds.center.z);

            return targetRigPosition + new Vector3(correctionX, 0f, correctionZ);
        }

        private static float ComputeCorrection(
            float min, float max,
            float boundMin, float boundMax,
            float frustumCenter, float boundCenter)
        {
            if (Mathf.Abs(min - max) > Mathf.Abs(boundMin - boundMax))
                return boundCenter - frustumCenter;

            if (min < boundMin)
                return boundMin - min;

            if (max > boundMax)
                return boundMax - max;

            return 0f;
        }
    }
}