using System;
using UnityEngine;

namespace BattleBase.SaveService
{
    [Serializable]
    public class TutorialData : ITutorialData
    {
        [SerializeField] private int _completedStagesCount;

        public TutorialData() { }

        public TutorialData(int completedStagesCount)
        {
            if (completedStagesCount < _completedStagesCount || completedStagesCount > _completedStagesCount)
                throw new ArgumentOutOfRangeException(nameof(completedStagesCount), completedStagesCount, null);

            _completedStagesCount = completedStagesCount;
        }

        public int CompletedStagesCount => _completedStagesCount;

        public void SetData(ITutorialData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            _completedStagesCount = data.CompletedStagesCount;
        }

        public bool IsDiffersFrom(ITutorialData other)
        {
            if (other == null)
                return true;

            return _completedStagesCount != other.CompletedStagesCount;
        }
    }
}