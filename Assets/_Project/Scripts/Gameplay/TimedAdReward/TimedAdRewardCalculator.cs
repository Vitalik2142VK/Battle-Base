using System;

namespace BattleBase.Gameplay.TimedAdReward
{
    public class TimedAdRewardCalculator
    {
        private readonly TimedAdRewardConfig _config;

        public TimedAdRewardCalculator(TimedAdRewardConfig config)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
        }

        public int Calculate(int maxConqueredTerritoryIndex, int claimCount)
        {
            if (maxConqueredTerritoryIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(maxConqueredTerritoryIndex));

            if (claimCount < 0)
                throw new ArgumentOutOfRangeException(nameof(claimCount));

            float baseForIndex = _config.BaseReward
                + maxConqueredTerritoryIndex * _config.RewardPerMaxConqueredIndex;

            float multiplier = 1f + _config.ClaimGrowthCoefficient * claimCount;
            float rawReward = baseForIndex * multiplier;

            return (int)Math.Round(rawReward);
        }
    }
}