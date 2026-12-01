using DG.Tweening;
using UnityEngine;

namespace BattleBase.Gameplay.TutorialSpace
{
    public class TutorialHoleSoftnessAnimationStep : TutorialStep
    {
        [SerializeField] private TutorialHole _hole;

        [Tooltip("Полных циклов (min → max → min) в секунду. 1 = один цикл в секунду.")]
        [SerializeField][Min(0.01f)] private float _speed = 1f;

        [SerializeField][Min(0f)] private float _minimum = 10f;
        [SerializeField][Min(0f)] private float _maximum = 30f;

        [Tooltip("Применяется к обеим половинам цикла (расширение и сужение). Для плавного пульса без рывков на крайних точках используйте InOut-эазы.")]
        [SerializeField] private Ease _ease = Ease.InOutQuad;

        [SerializeField] private bool _restorePrevious = true;

        private Tween _tween;
        private float _previousSoftness;

        protected override void OnActivated()
        {
            if (_hole == null)
            {
                Debug.LogError($"{nameof(TutorialHoleSoftnessAnimationStep)}: _hole is not assigned", this);

                Complete();

                return;
            }

            if (_maximum <= _minimum)
            {
                Debug.LogError(
                    $"{nameof(TutorialHoleSoftnessAnimationStep)}: _maximum ({_maximum}) " +
                    $"must be greater than _minimum ({_minimum})", this);

                Complete();

                return;
            }

            _tween?.Kill();
            _previousSoftness = _hole.EdgeSoftness;
            float halfCycleDuration = 0.5f / Mathf.Max(0.01f, _speed);

            _tween = DOTween.Sequence()
                .Append(CreateLeg(_minimum, _maximum, halfCycleDuration))
                .Append(CreateLeg(_maximum, _minimum, halfCycleDuration))
                .SetLoops(-1, LoopType.Restart)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject);

            Complete();
        }

        protected override void OnDeactivated()
        {
            _tween?.Kill();
            _tween = null;

            if (_restorePrevious && _hole != null)
                _hole.SetEdgeSoftness(_previousSoftness);
        }

        private void OnDestroy()
        {
            _tween?.Kill();
            _tween = null;
        }

        private Tweener CreateLeg(float from, float to, float duration)
        {
            return DOTween
                .To(
                    () => _hole.EdgeSoftness,
                    v =>
                    {
                        if (_hole == null)
                            return;

                        _hole.SetEdgeSoftness(v);
                    },
                    to,
                    duration)
                .From(from)
                .SetEase(_ease);
        }
    }
}