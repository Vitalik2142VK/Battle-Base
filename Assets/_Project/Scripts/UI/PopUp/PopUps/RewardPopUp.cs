using System.Collections;
using BattleBase.UI.Buttons;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BattleBase.UI.PopUps
{
    public class RewardPopUp : PopUp
    {
        [SerializeField] private TMP_Text _credits;
        [SerializeField] private ButtonClickHandler[] _buttons;
        [SerializeField] private float _animationDuration = 0.5f;
        [SerializeField] private float _delayBeforeAdditional;
        [SerializeField] private float _delayBeforeOtherButtons = 0.5f;

        private Coroutine _animationCoroutine;
        private Tween _creditsTween;

        protected long CurrentCredits { get; private set; }

        protected virtual void OnDisable()
        {
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
                _animationCoroutine = null;
            }

            _creditsTween?.Kill();
            _creditsTween = null;
        }

        public virtual void ShowCredits(long basic, long additional)
        {
            CurrentCredits = basic + additional;
            _credits.text = basic.ToString();

            HideAllButtons();

            if (_animationCoroutine != null)
                StopCoroutine(_animationCoroutine);

            _creditsTween?.Kill();
            _animationCoroutine = StartCoroutine(AnimateCredits(basic, additional));
        }

        protected void AnimateCreditsTo(long targetCredits)
        {
            long startCredits = CurrentCredits;
            CurrentCredits = targetCredits;

            _creditsTween?.Kill();
            _creditsTween = CreateCreditsTween(startCredits, targetCredits);
        }

        protected virtual void HideAllButtons()
        {
            if (_buttons == null)
                return;

            foreach (ButtonClickHandler button in _buttons)
            {
                if (button != null)
                    button.Hide();
            }
        }

        protected virtual IEnumerator ShowPriorityButtons()
        {
            yield break;
        }

        private Tween CreateCreditsTween(long startCredits, long targetCredits)
        {
            long current = startCredits;

            return DOTween.To(
                    () => current,
                    x => current = x,
                    targetCredits,
                    _animationDuration)
                .OnUpdate(() =>
                {
                    if (_credits != null)
                        _credits.text = current.ToString();
                })
                .SetEase(Ease.OutQuad);
        }

        private IEnumerator AnimateCredits(long basic, long additional)
        {
            yield return new WaitForSecondsRealtime(_delayBeforeAdditional);

            long target = basic + additional;

            _creditsTween = CreateCreditsTween(basic, target);

            yield return _creditsTween.WaitForCompletion();

            _creditsTween = null;

            CurrentCredits = target;

            if (_credits != null)
                _credits.text = CurrentCredits.ToString();

            yield return ShowPriorityButtons();

            yield return new WaitForSecondsRealtime(_delayBeforeOtherButtons);

            if (_buttons != null)
            {
                foreach (ButtonClickHandler button in _buttons)
                {
                    if (button != null)
                        button.Show();
                }
            }

            _animationCoroutine = null;
        }
    }
}