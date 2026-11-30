using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BattleBase.Gameplay.TutorialSpace
{
    [RequireComponent(typeof(Image))]
    public class TutorialCircle : MonoBehaviour, IPointerClickHandler
    {
        private const string HoleCenterPropertyName = "_HoleCenter";
        private const string HoleRadiusPropertyName = "_HoleRadius";
        private const string PanelMissingMessage = "Image is missing on the tutorial circle.";
        private const string MainCameraMissingMessage = "Main camera is missing.";
        private const string CanvasMissingMessage = "Canvas is missing in parents.";
        private const string CutoutMaterialMissingMessage = "Panel material must use the BattleBase/UI/TutorialCutout shader.";

        private static readonly int HoleCenterPropertyId = Shader.PropertyToID(HoleCenterPropertyName);
        private static readonly int HoleRadiusPropertyId = Shader.PropertyToID(HoleRadiusPropertyName);

        [SerializeField] private float _baseRadius = 100f;

        private Image _panel;
        private Material _materialInstance;
        private Canvas _rootCanvas;
        private Camera _gameplayCamera;
        private Vector2 _holeCenter;
        private float _holeRadius;

        public event Action AnyClicked;
        public event Action CircleClicked;
        public event Action PanelClicked;

        private void OnDestroy()
        {
            if (_materialInstance != null)
                Destroy(_materialInstance);
        }

        public void Initialize()
        {
            Image panel = GetComponent<Image>();
            _panel = panel != null ? panel : throw new InvalidOperationException(PanelMissingMessage);

            Camera mainCamera = Camera.main;
            _gameplayCamera = mainCamera != null ? mainCamera : throw new InvalidOperationException(MainCameraMissingMessage);

            Canvas parentCanvas = GetComponentInParent<Canvas>(true);
            _rootCanvas = parentCanvas != null ? parentCanvas.rootCanvas : throw new InvalidOperationException(CanvasMissingMessage);

            Material sourceMaterial = _panel.material;

            if (sourceMaterial.HasProperty(HoleRadiusPropertyId) == false)
                throw new InvalidOperationException(CutoutMaterialMissingMessage);

            _materialInstance = new Material(sourceMaterial);
            _panel.material = _materialInstance;

            Hide();
        }

        public void Show(float sizeMultiplier, Vector3 worldPosition)
        {
            Vector3 screenPoint = _gameplayCamera.WorldToScreenPoint(worldPosition);

            bool hasLocalPoint = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _panel.rectTransform,
                screenPoint,
                GetCanvasCamera(),
                out Vector2 localPoint);

            if (hasLocalPoint == false)
            {
                Hide();

                return;
            }

            _holeCenter = localPoint;
            _holeRadius = _baseRadius * sizeMultiplier;

            _materialInstance.SetVector(HoleCenterPropertyId, _holeCenter);
            _materialInstance.SetFloat(HoleRadiusPropertyId, _holeRadius);

            _panel.enabled = true;
        }

        public void Hide() =>
            _panel.enabled = false;

        public bool IsPointerInsideHole(Vector2 screenPosition)
        {
            bool hasLocalPoint = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _panel.rectTransform,
                screenPosition,
                GetCanvasCamera(),
                out Vector2 localPoint);

            if (hasLocalPoint == false)
                return false;

            return (localPoint - _holeCenter).sqrMagnitude <= _holeRadius * _holeRadius;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            bool isInsideHole = IsPointerInsideHole(eventData.position);

            if (isInsideHole)
                CircleClicked?.Invoke();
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