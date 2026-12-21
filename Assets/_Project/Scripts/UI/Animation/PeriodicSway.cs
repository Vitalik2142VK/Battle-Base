using DG.Tweening;
using UnityEngine;

namespace BattleBase.UI.Animation
{
    public class PeriodicSway : MonoBehaviour
    {
        [SerializeField][Min(0.01f)] private float _duration = 0.5f;
        [SerializeField][Min(0.1f)] private float _interval = 2f;
        [SerializeField] private float _positionStrength = 4f;
        [SerializeField] private float _rotationStrength = 6f;
        [SerializeField][Min(1)] private int _vibrato = 8;
        [SerializeField] private float _randomness = 90f;

        private Sequence _sequence;
        private Vector3 _originalLocalPosition;
        private Quaternion _originalLocalRotation;
        private bool _isPlaying;

        private void Awake()
        {
            _originalLocalPosition = transform.localPosition;
            _originalLocalRotation = transform.localRotation;
        }

        private void OnDisable() =>
            Stop();

        public void Play()
        {
            if (_isPlaying)
                return;

            _isPlaying = true;
            StartSway();
        }

        public void Stop()
        {
            if (_isPlaying == false && _sequence == null)
            {
                ResetTransform();

                return;
            }

            _isPlaying = false;

            if (_sequence != null)
            {
                _sequence.Kill();
                _sequence = null;
            }

            transform.DOKill();
            ResetTransform();
        }

        private void StartSway()
        {
            if (_sequence != null)
            {
                _sequence.Kill();
                _sequence = null;
            }

            float pause = Mathf.Max(0f, _interval - _duration);

            _sequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject)
                .AppendCallback(PlayOneSway)
                .AppendInterval(_duration)
                .AppendInterval(pause)
                .SetLoops(-1, LoopType.Restart);
        }

        private void PlayOneSway()
        {
            transform
                .DOShakePosition(_duration, _positionStrength, _vibrato, _randomness, false, false)
                .SetUpdate(true)
                .SetLink(gameObject);

            transform
                .DOShakeRotation(_duration, _rotationStrength, _vibrato, _randomness, false)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        private void ResetTransform()
        {
            transform.SetLocalPositionAndRotation(_originalLocalPosition, _originalLocalRotation);
        }
    }
}