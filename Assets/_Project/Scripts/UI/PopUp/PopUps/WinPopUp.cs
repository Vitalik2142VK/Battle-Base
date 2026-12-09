using System;
using System.Collections;
using BattleBase.AdvService;
using BattleBase.UI.Buttons;
using BattleBase.Utils.Constants;
using UnityEngine;
using VContainer;

namespace BattleBase.UI.PopUps
{
    public class WinPopUp : RewardPopUp
    {
        [SerializeField] private ButtonClickHandler _rewardDoublingButton;
        [SerializeField] private float _delayBeforeDoublingButton = 0.5f;

        private IAdvertisingService _advertisingService;
        private bool _isRewardDoubled;

        public event Action<long> RewardIncreased;

        [Inject]
        public void Construct(IAdvertisingService advertisingService) =>
            _advertisingService = advertisingService ?? throw new ArgumentNullException(nameof(advertisingService));

        private void OnEnable()
        {
            _rewardDoublingButton.Clicked += OnRewardDoublingButtonClicked;
            _advertisingService.RewardAdvShown += OnRewardAdvShown;
            _advertisingService.RewardAdvClosed += OnRewardAdvClosed;
        }

        protected override void OnDisable()
        {
            _rewardDoublingButton.Clicked -= OnRewardDoublingButtonClicked;
            _advertisingService.RewardAdvShown -= OnRewardAdvShown;
            _advertisingService.RewardAdvClosed -= OnRewardAdvClosed;

            base.OnDisable();
        }

        public override void ShowCredits(long basic, long additional)
        {
            _isRewardDoubled = false;

            base.ShowCredits(basic, additional);
        }

        protected override void HideAllButtons()
        {
            if (_rewardDoublingButton != null)
                _rewardDoublingButton.Hide();

            base.HideAllButtons();
        }

        protected override IEnumerator ShowPriorityButtons()
        {
            yield return new WaitForSecondsRealtime(_delayBeforeDoublingButton);

            if (_rewardDoublingButton != null)
                _rewardDoublingButton.Show();
        }

        private void OnRewardDoublingButtonClicked()
        {
            _rewardDoublingButton.Hide();
            _advertisingService.ShowRewardedAdv(AdvertisingRewardNames.RewardDoubling);
        }

        private void OnRewardAdvShown(string id)
        {
            if (id != AdvertisingRewardNames.RewardDoubling || _isRewardDoubled)
                return;

            _isRewardDoubled = true;
            _rewardDoublingButton.Hide();

            long targetCredits = CurrentCredits * 2;
            long additionalReward = targetCredits - CurrentCredits;

            AnimateCreditsTo(targetCredits);
            RewardIncreased?.Invoke(additionalReward);
        }

        private void OnRewardAdvClosed()
        {
            if (_isRewardDoubled)
                return;

            _rewardDoublingButton.Show();
        }
    }
}