using BattleBase.Gameplay.Actors;
using BattleBase.Utils.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace BattleBase.Gameplay.AI.Tactics.Attack
{
    [CreateAssetMenu(fileName = nameof(SpawnUnitsTacticSetting),
    menuName = AssetMenuPaths.ScriptableObjects + nameof(BrainConfig) + "/" + nameof(SpawnUnitsTacticSetting))]
    public class SpawnUnitsTacticSetting : TacticSetting, ISpawnUnitsTacticSetting
    {
        [Space]
        [Header("Unique")]
        [SerializeField] private ActorConfig[] _unitFactoriesConfigs;
        [FormerlySerializedAs("_forbiddenUnitsConfigs")]
        [SerializeField] private ActorConfig[] _allowedUnitsConfigs;
        [SerializeField][Range(3, 10)] private int _maxNumSpawn = 7;
        [SerializeField][Range(1, 5)] private int _minNumSpawn = 2;

        private string[] _unitFactoriesIds;
        private string[] _allowedUnitsIds;

        public IEnumerable<string> UnitFactoriesIds => GetUnitFactoriesIds();

        public IEnumerable<string> AllowedUnitsIds => GetAllowedUnitsIds();

        public TacticCategory Category => TacticCategory.Attack;

        public int MaxNumSpawn => _maxNumSpawn;

        public int MinNumSpawn => _minNumSpawn;

        private void OnValidate()
        {
            if (_maxNumSpawn <= _minNumSpawn)
                _minNumSpawn = _maxNumSpawn - 1;
        }

        private string[] GetAllowedUnitsIds()
        {
            if (_allowedUnitsIds != null && _allowedUnitsIds.Length > 0)
                return _allowedUnitsIds;

            _allowedUnitsIds = _allowedUnitsConfigs
                .Select(c => c.Data.Id)
                .ToArray();

            return _allowedUnitsIds;
        }

        private string[] GetUnitFactoriesIds()
        {
            if (_unitFactoriesIds != null && _unitFactoriesIds.Length > 0)
                return _unitFactoriesIds;

            _unitFactoriesIds = _unitFactoriesConfigs
                .Select(c => c.Data.Id)
                .ToArray();

            return _unitFactoriesIds;
        }
    }
}