using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialHole : MonoBehaviour, IPointerClickHandler
    {
        private const string HoleCenterPropertyName = "_HoleCenter";
        private const string HoleRadiusPropertyName = "_HoleRadius";
        private const string EdgeSoftnessPropertyName = "_EdgeSoftness";

        private const string HoleMissingMessage = "Image is missing on the tutorial hole.";
        private const string MainCameraMissingMessage = "Main camera is missing.";
        private const string CanvasMissingMessage = "Canvas is missing in parents.";
        private const string CutoutMaterialMissingMessage = "Panel material must use the BattleBase/UI/TutorialCutout shader.";

        private static readonly int HoleCenterPropertyId =
            Shader.PropertyToID(HoleCenterPropertyName);

        private static readonly int HoleRadiusPropertyId =
            Shader.PropertyToID(HoleRadiusPropertyName);

        private static readonly int EdgeSoftnessPropertyId =
    Shader.PropertyToID(EdgeSoftnessPropertyName);

        [SerializeField] private Canvas _rootCanvas;
        [SerializeField] private Image _hole;
        [SerializeField] private Camera _gameplayCamera;
        [SerializeField, Min(0f)] private float _baseRadius = 70f;
        [SerializeField, Min(0f)] private float _baseEdgeSoftness = 20f;

        private Material _materialInstance;

        private Vector2 _holeCenter;
        private float _holeRadius;
        private float _scale = 1f;
        private float _edgeSoftness;

        public bool IsShown =>
            _hole != null &&
            _hole.enabled &&
            _hole.gameObject.activeInHierarchy;

        public float Scale => _scale;

        public Vector2 Position => _holeCenter;

        public float EdgeSoftness => _edgeSoftness;

        public event Action AnyClicked;
        public event Action HoleClicked;
        public event Action PanelClicked;

        private void Awake()
        {
            if (_hole == null)
                throw new MissingReferenceException(HoleMissingMessage);

            if (_rootCanvas == null)
                throw new MissingReferenceException(CanvasMissingMessage);

            if (_gameplayCamera == null)
                _gameplayCamera = Camera.main;

            if (_gameplayCamera == null)
                throw new MissingReferenceException(MainCameraMissingMessage);
        }

        private void OnDestroy()
        {
            if (_materialInstance != null)
                Destroy(_materialInstance);
        }

        public void Initialize()
        {
            if (_materialInstance != null)
                return;

            Material sourceMaterial = _hole.material;

            if (sourceMaterial == null ||
                sourceMaterial.HasProperty(HoleCenterPropertyId) == false ||
                sourceMaterial.HasProperty(HoleRadiusPropertyId) == false)
            {
                throw new InvalidOperationException(CutoutMaterialMissingMessage);
            }

            _materialInstance = new Material(sourceMaterial);
            _hole.material = _materialInstance;

            SetLocalPosition(_holeCenter);
            SetScale(_scale);
            SetEdgeSoftness(_baseEdgeSoftness);
            Hide();
        }

        public void Show() =>
            _hole.enabled = true;

        public void Hide() =>
            _hole.enabled = false;

        public void SetScale(float scale)
        {
            _scale = Mathf.Max(0f, scale);
            _holeRadius = _baseRadius * _scale;
            _materialInstance.SetFloat(HoleRadiusPropertyId, _holeRadius);
        }

        public void SetPosition(Vector3 worldPosition)
        {
            Vector3 screenPoint = _gameplayCamera.WorldToScreenPoint(worldPosition);

            if (screenPoint.z <= 0f)
                return;

            SetScreenPosition(screenPoint);
        }

        public void SetPosition(RectTransform target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            Canvas targetCanvas = target.GetComponentInParent<Canvas>();

            if (targetCanvas == null)
                throw new InvalidOperationException(CanvasMissingMessage);

            Canvas targetRootCanvas = targetCanvas.rootCanvas;

            Camera targetCamera = targetRootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : targetRootCanvas.worldCamera != null
                    ? targetRootCanvas.worldCamera
                    : _gameplayCamera;

            Vector3 worldCenter = target.TransformPoint(target.rect.center);

            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
                targetCamera,
                worldCenter);

            SetScreenPosition(screenPoint);
        }

        public void SetEdgeSoftness(float value)
        {
            _edgeSoftness = Mathf.Max(0f, value);

            if (_materialInstance == null)
                return;

            _materialInstance.SetFloat(EdgeSoftnessPropertyId, _edgeSoftness);
        }

        public void SetLocalPosition(Vector2 localPosition)
        {
            _holeCenter = localPosition;
            _materialInstance.SetVector(HoleCenterPropertyId, _holeCenter);
        }

        private void SetScreenPosition(Vector2 screenPosition)
        {
            bool hasLocalPoint = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _hole.rectTransform,
                screenPosition,
                GetCanvasCamera(),
                out Vector2 localPoint);

            if (hasLocalPoint == false)
                return;

            SetLocalPosition(localPoint);
        }

        public bool IsPointerInsideHole(Vector2 screenPosition)
        {
            if (IsShown == false || _holeRadius <= 0f)
                return false;

            bool hasLocalPoint = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _hole.rectTransform,
                screenPosition,
                GetCanvasCamera(),
                out Vector2 localPoint);

            if (hasLocalPoint == false)
                return false;

            return (localPoint - _holeCenter).sqrMagnitude <=
                   _holeRadius * _holeRadius;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            bool isInsideHole = IsPointerInsideHole(eventData.position);

            if (isInsideHole)
                HoleClicked?.Invoke();
            else
                PanelClicked?.Invoke();

            AnyClicked?.Invoke();
        }

        private Camera GetCanvasCamera() =>
            _rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : _gameplayCamera;
    }
}