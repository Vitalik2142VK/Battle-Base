using UnityEngine;

namespace BattleBase.Gameplay.TimedAdReward
{
    [CreateAssetMenu(
        fileName = nameof(TimedAdRewardConfig),
        menuName = "ScriptableObjects/TimedAdReward/TimedAdRewardConfig")]
    public class TimedAdRewardConfig : ScriptableObject
    {
        [SerializeField][Min(1f)] private float _timerDurationSeconds = 180f;
        [SerializeField][Min(0)] private int _baseReward = 1700;
        [SerializeField][Min(0f)] private float _rewardPerMaxConqueredIndex = 17.5f;
        [SerializeField][Min(0f)] private float _claimGrowthCoefficient = 0.05f;

        public float TimerDurationSeconds => _timerDurationSeconds;

        public int BaseReward => _baseReward;

        public float RewardPerMaxConqueredIndex => _rewardPerMaxConqueredIndex;

        public float ClaimGrowthCoefficient => _claimGrowthCoefficient;
    }
}