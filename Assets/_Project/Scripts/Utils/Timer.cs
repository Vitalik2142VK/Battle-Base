using System;

namespace BattleBase.Utils
{
    public class Timer
    {
        private float _timeWait;
        private float _waitingTime = 0;

        public Timer(float timeWait = 1f)
        {
            if (timeWait <= 0)
                throw new ArgumentOutOfRangeException(nameof(timeWait));

            _timeWait = timeWait;
            _waitingTime = 0;
        }

        public float RemainingTime => Math.Max(0f, _waitingTime);

        public bool IsTimeUp => _waitingTime <= 0;

        public void Tick(float delta)
        {
            if (delta < 0)
                throw new ArgumentOutOfRangeException(nameof(delta));

            if (delta == 0)
                return;

            if (IsTimeUp == false)
                _waitingTime -= delta;
        }

        public void RestartTimer()
        {
            _waitingTime = _timeWait;
        }

        public void SetWaitTime(float timeWait)
        {
            if (timeWait <= 0)
                throw new ArgumentOutOfRangeException(nameof(timeWait));

            _timeWait = timeWait;
        }
    }
}