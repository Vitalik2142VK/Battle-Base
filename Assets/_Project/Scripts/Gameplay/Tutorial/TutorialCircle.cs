using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BattleBase.Gameplay.TutorialSpace
{
    [RequireComponent(typeof(Mask))]
    public class TutorialCircle : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private RectTransform _backgroundChild;
        [SerializeField] private TutorialPanelClickHandler _panelClickHandler;

        private Canvas _parentCanvas;
        private RectTransform _canvasRectTransform;
        private Vector2 _initialSize;
        private Camera _camera;

        public event Action AnyClicked;
        public event Action CircleClicked;
        public event Action PanelClicked;

        private void Awake()
        {
            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();

            if (_backgroundChild == null)
                _backgroundChild = transform.GetChild(0).GetComponent<RectTransform>();

            if (_panelClickHandler == null)
                _panelClickHandler = GetComponentInChildren<TutorialPanelClickHandler>();
        }

        private void OnEnable() =>
            _panelClickHandler.Clicked += OnPanelClicked;

        private void OnDisable() =>
            _panelClickHandler.Clicked -= OnPanelClicked;

        public void Initialize()
        {
            _camera = Camera.main;
            _parentCanvas = GetComponentInParent<Canvas>();
            _canvasRectTransform = _parentCanvas.GetComponent<RectTransform>();
            _initialSize = _rectTransform.sizeDelta;
            Hide();
        }

        public void Show(float sizeMultiplier, Vector3 worldPosition)
        {
            SetPosition(worldPosition);
            SetSize(sizeMultiplier);

            gameObject.SetActive(true);
            _panelClickHandler.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            _panelClickHandler.SetActive(false);
        }

        private void SetPosition(Vector3 worldPosition)
        {
            Vector2 screenPoint = _camera.WorldToScreenPoint(worldPosition);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRectTransform,
                screenPoint,
                null,
                out Vector2 localPoint);

            _rectTransform.anchoredPosition = localPoint;
        }

        private void SetSize(float sizeMultiplier) =>
            _rectTransform.sizeDelta = _initialSize * sizeMultiplier;

        public void OnPointerClick(PointerEventData eventData)
        {
            CircleClicked?.Invoke();
            AnyClicked?.Invoke();
        }

        private void OnPanelClicked()
        {
            PanelClicked?.Invoke();
            AnyClicked?.Invoke();
        }
    }
}