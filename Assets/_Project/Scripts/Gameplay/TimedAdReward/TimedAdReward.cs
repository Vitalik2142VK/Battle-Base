using System;
using BattleBase.AdvService;
using BattleBase.DI;
using BattleBase.Gameplay.Actors;
using BattleBase.Gameplay.Actors.Economy;
using BattleBase.Gameplay.Map;
using BattleBase.UI.Animation;
using BattleBase.UI.Buttons;
using BattleBase.UpdateService;
using BattleBase.Utils;
using BattleBase.Utils.Constants;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace BattleBase.Gameplay.TimedAdReward
{
    public class TimedAdReward : MonoBehaviour, IInjectable
    {
        private const int SecondsPerMinute = 60;

        [SerializeField] private TimedAdRewardConfig _config;
        [SerializeField] private ButtonClickHandler _button;
        [SerializeField] private TMP_Text _timerText;
        [SerializeField] private TMP_Text _rewardPreviewText;
        [SerializeField] private Image _fillImage;
        [SerializeField] private GameObject _dimmer;
        [SerializeField] private GameObject _adIcon;
        [SerializeField] private TimedAdRewardReceivedPopUp _receivedPopUp;
        [SerializeField] private PeriodicSway _periodicSway;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float _availableAlpha = 1f;
        [SerializeField] private float _notAvailableAlpha = 0.4f;

        private IAdvertisingService _advertisingService;
        private IAdvancedMaterialRegistry _materialRegistry;
        private TerritoriesModel _territoriesModel;
        private IUpdater _updater;
        private TimedAdRewardCalculator _calculator;
        private Timer _timer;
        private int _claimCount;
        private bool _isWaitingForReward;

        [Inject]
        public void Construct(
            IAdvertisingService advertisingService,
            IAdvancedMaterialRegistry materialRegistry,
            TerritoriesModel territoriesModel,
            IUpdater updater)
        {
            _advertisingService = advertisingService ?? throw new ArgumentNullException(nameof(advertisingService));
            _materialRegistry = materialRegistry ?? throw new ArgumentNullException(nameof(materialRegistry));
            _territoriesModel = territoriesModel ?? throw new ArgumentNullException(nameof(territoriesModel));
            _updater = updater ?? throw new ArgumentNullException(nameof(updater));
        }

        private void Awake()
        {
            if (_config == null)
                throw new NullReferenceException(nameof(_config));

            if (_button == null)
                throw new NullReferenceException(nameof(_button));

            if (_timerText == null)
                throw new NullReferenceException(nameof(_timerText));

            if (_rewardPreviewText == null)
                throw new NullReferenceException(nameof(_rewardPreviewText));

            if (_fillImage == null)
                throw new NullReferenceException(nameof(_fillImage));

            if (_dimmer == null)
                throw new NullReferenceException(nameof(_dimmer));

            if (_adIcon == null)
                throw new NullReferenceException(nameof(_adIcon));

            if (_receivedPopUp == null)
                throw new NullReferenceException(nameof(_receivedPopUp));

            _calculator = new TimedAdRewardCalculator(_config);
            _timer = new Timer(_config.TimerDurationSeconds);
            _claimCount = 0;
            _isWaitingForReward = false;
        }

        private void Start()
        {
            _timer.RestartTimer();
            _isWaitingForReward = false;
            SetButtonAvailable(false);
            SetReadyVisuals(false);
            RefreshRewardPreview();
            RefreshVisuals();
        }

        private void OnEnable()
        {
            _button.Clicked += OnButtonClicked;
            _advertisingService.RewardAdvShown += OnRewardAdvShown;
            _advertisingService.RewardAdvClosed += OnRewardAdvClosed;
            _updater.Subscribe(OnUpdate, UpdateType.Update);
        }

        private void OnDisable()
        {
            _button.Clicked -= OnButtonClicked;
            _advertisingService.RewardAdvShown -= OnRewardAdvShown;
            _advertisingService.RewardAdvClosed -= OnRewardAdvClosed;
            _updater.Unsubscribe(OnUpdate, UpdateType.Update);
            SetReadyVisuals(false);
        }

        private void OnUpdate(float deltaTime)
        {
            if (_timer.IsTimeUp)
                return;

            _timer.Tick(deltaTime);
            RefreshVisuals();

            if (_timer.IsTimeUp)
                OnTimerCompleted();
        }

        private void OnButtonClicked()
        {
            if (_timer.IsTimeUp == false)
                return;

            if (_isWaitingForReward)
                return;

            _isWaitingForReward = true;
            SetButtonAvailable(false);
            SetReadyVisuals(false);
            _advertisingService.ShowRewardedAdv(AdvertisingRewardNames.TimedAdReward);
        }

        private void OnRewardAdvShown(string id)
        {
            if (id != AdvertisingRewardNames.TimedAdReward)
                return;

            if (_isWaitingForReward == false)
                return;

            _isWaitingForReward = false;

            int maxConqueredIndex = _territoriesModel.GetMaxConqueredTerritoryIndex();
            int reward = _calculator.Calculate(maxConqueredIndex, _claimCount);

            _materialRegistry.AddMaterials(TeamType.Player, reward);
            _claimCount++;

            _receivedPopUp.ShowReward(reward);

            _timer.RestartTimer();
            SetButtonAvailable(false);
            SetReadyVisuals(false);
            RefreshRewardPreview();
            RefreshVisuals();
        }

        private void OnRewardAdvClosed()
        {
            if (_isWaitingForReward == false)
                return;

            _isWaitingForReward = false;

            if (_timer.IsTimeUp)
            {
                SetButtonAvailable(true);
                SetReadyVisuals(true);
            }
        }

        private void OnTimerCompleted()
        {
            SetButtonAvailable(true);
            SetReadyVisuals(true);
            _timerText.text = string.Empty;
            _fillImage.fillAmount = 0f;
        }

        private void SetButtonAvailable(bool isAvailable) =>
            _button.SetInteractable(isAvailable);

        private void SetReadyVisuals(bool isReady)
        {
            if (_adIcon != null)
                _adIcon.SetActive(isReady);

            if (_dimmer != null)
                _dimmer.SetActive(isReady == false);

            if (_canvasGroup != null)
                _canvasGroup.alpha = isReady ? _availableAlpha : _notAvailableAlpha;

            if (isReady)
            {
                if (_periodicSway != null)
                    _periodicSway.Play();

                return;
            }

            if (_periodicSway != null)
                _periodicSway.Stop();
        }

        private void RefreshVisuals()
        {
            if (_timer.IsTimeUp)
            {
                _timerText.text = string.Empty;
                _fillImage.fillAmount = 0f;

                return;
            }

            float remaining = _timer.RemainingTime;
            float duration = _config.TimerDurationSeconds;

            _fillImage.fillAmount = remaining / duration;

            int totalSeconds = Mathf.CeilToInt(remaining);
            int minutes = totalSeconds / SecondsPerMinute;
            int seconds = totalSeconds % SecondsPerMinute;

            _timerText.text = $"{minutes}:{seconds:00}";
        }

        private void RefreshRewardPreview()
        {
            int maxConqueredIndex = _territoriesModel.GetMaxConqueredTerritoryIndex();
            int reward = _calculator.Calculate(maxConqueredIndex, _claimCount);

            _rewardPreviewText.text = $"+{reward}";
        }
    }
}