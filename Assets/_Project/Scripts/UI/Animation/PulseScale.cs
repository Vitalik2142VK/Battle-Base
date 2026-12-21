using DG.Tweening;
using UnityEngine;

namespace BattleBase.UI.Animation
{
    public class PulseScale : MonoBehaviour
    {
        private const float DefaultScale = 1f;

        [SerializeField][Min(0.01f)] private float _targetScale = 1.1f;
        [SerializeField][Min(0.01f)] private float _duration = 1f;

        private Tween _tween;

        private void OnEnable() =>
            StartPulse();

        private void OnDisable() =>
            StopPulse();

        private void StartPulse()
        {
            StopPulse();

            transform.localScale = Vector3.one * DefaultScale;

            _tween = transform
                .DOScale(_targetScale, _duration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void StopPulse()
        {
            if (_tween != null)
            {
                _tween.Kill();
                _tween = null;
            }

            transform.localScale = Vector3.one * DefaultScale;
        }
    }
}