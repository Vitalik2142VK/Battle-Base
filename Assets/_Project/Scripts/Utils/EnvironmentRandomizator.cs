using BattleBase.Gameplay.Levels;
using BattleBase.Gameplay.Map;
using UnityEngine;

namespace BattleBase.Utils
{
    public class EnvironmentRandomizator : MonoBehaviour
    {
        [SerializeField] private TerritoryConfig[] _territoryConfigs;
        [SerializeField] private EnvironmentConfig[] _environmentConfigs;

        [ContextMenu(nameof(EstablisRandomEnvironment))]
        public void EstablisRandomEnvironment()
        {
            EnvironmentConfig environmentConfig;

            foreach (var config in _territoryConfigs)
            {
                int randomId = Random.Range(0, _environmentConfigs.Length);
                environmentConfig = _environmentConfigs[randomId];
                config.SetEnvironmentConfig(environmentConfig);
            }
        }
    }
}