using BattleBase.Gameplay.Actors;
using BattleBase.Gameplay.AI;
using BattleBase.Gameplay.Levels;
using BattleBase.Localization;
using BattleBase.Utils.Constants;
using System.Collections.Generic;
using UnityEngine;

namespace BattleBase.Gameplay.Map
{
    [CreateAssetMenu(
        fileName = nameof(TerritoryConfig),
        menuName = AssetMenuPaths.ScriptableObjects + nameof(TerritoryConfig))]
    public class TerritoryConfig : ScriptableObject, ITerritoryInfo
    {
        [SerializeField] private LanguageTextsSet _territoryName;
        [SerializeField] private EnvironmentConfig _environmentConfig;
        [SerializeField][Min(0)] private int _creditsForFirstVictory;
        [SerializeField] private BrainConfig _brainConfig;
        [SerializeField][Range(0, 1f)] private float _upgradeActrosCoefficient;
        [SerializeField] private ActorConfig[] _actorsToOpen;
        [SerializeField] private ActorConfig[] _bannedActors;

        public IActorConfig[] ActorsToOpen => _actorsToOpen;

        public IEnumerable<IActorConfig> BannedActors => _bannedActors;

        public ILanguageTextsSet TerritoryName => _territoryName;

        public IBrainConfig BrainConfig => _brainConfig;

        public IEnvironmentConfig EnvironmentConfig => _environmentConfig;

        public float UpgradeActrosCoefficient => _upgradeActrosCoefficient;

        public long CreditsForFirstVictory => _creditsForFirstVictory;
#if UNITY_EDITOR
        public void SetEnvironmentConfig(EnvironmentConfig environmentConfig)
        {
            if (environmentConfig == null)
                throw new System.ArgumentNullException(nameof(environmentConfig));

            _environmentConfig = environmentConfig;
        }
#endif
    }
}