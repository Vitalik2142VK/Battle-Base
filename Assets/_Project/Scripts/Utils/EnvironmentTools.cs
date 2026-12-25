using BattleBase.Gameplay.Levels;
using BattleBase.Gameplay.Map;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BattleBase.Utils
{
    public class EnvironmentTools : MonoBehaviour
    {
        [SerializeField] private TerritoryConfig[] _territoryConfigs;
        [SerializeField] private EnvironmentConfig[] _environmentConfigs;

        [ContextMenu(nameof(EstablisRandomEnvironment))]
        public void EstablisRandomEnvironment()
        {
            EnvironmentConfig environmentConfig;
            List<EnvironmentConfig> environmentConfigs = new(_environmentConfigs);

            foreach (var config in _territoryConfigs)
            {
                if (environmentConfigs.Count == 1)
                {
                    environmentConfig = environmentConfigs[0];
                    environmentConfigs.Clear();
                    environmentConfigs.AddRange(_environmentConfigs);
                }
                else
                {
                    int randomId = Random.Range(0, environmentConfigs.Count);
                    environmentConfig = environmentConfigs[randomId];
                    environmentConfigs.RemoveAt(randomId);
                }

                config.SetEnvironmentConfig(environmentConfig);

#if UNITY_EDITOR
                EditorUtility.SetDirty(config);
#endif
            }
#if UNITY_EDITOR
            AssetDatabase.SaveAssets(); 
#endif
        }

        [ContextMenu(nameof(CountTerritoryConfig))]
        public void CountTerritoryConfig()
        {
            foreach (var config in _environmentConfigs)
            {
                int count = 0;

                foreach (var territoryConfig in _territoryConfigs)
                {
                    if ((EnvironmentConfig)territoryConfig.EnvironmentConfig == config)
                        count++;
                }

                Debug.Log($"Territory.name - {config.name} || count == {count}");
            }
        }
    }
}