using BattleBase.Core.Formatting.CompactNumber;
using BattleBase.ShopSystem;
using UnityEngine;

namespace BattleBase.Utils
{
    public class NeededGoldCounter : MonoBehaviour
    {
        [SerializeField] private ActorsUpgradeConfig _config;

        private void OnValidate()
        {
            if (_config == null)
                throw new System.NullReferenceException(nameof(_config));
        }

        [ContextMenu(nameof(Count))]
        public void Count()
        {
            long goldCount = 0;

            foreach (var info in _config.Infos)
                goldCount += CalculateUpgradeActor(info.PanelInfo);

            Debug.Log($"Number gold for full upgrade = '{CompactNumberFormatter.Format(goldCount)}'");
        }

        private long CalculateUpgradeActor(IUpgradeStatsInfo statsInfo)
        {
            long result = 0;

            result += CalculateUpgradeInfo(statsInfo.HealthInfo);
            result += CalculateUpgradeInfo(statsInfo.DamageInfo);
            result += CalculateUpgradeInfo(statsInfo.SpeedInfo);

            return result;
        }

        private long CalculateUpgradeInfo(IUpgradeInfo upgradeInfo)
        {
            long result = 0;

            foreach (var price in upgradeInfo.Levels)
                result += price;

            return result;
        }
    }
}